using System;
using System.Linq;
using System.Windows;
using BankIsra.DB;
using BankIsra.Models;

namespace BankIsra.View
{
    /// <summary>
    /// Interaction logic for Loans.xaml
    /// This window allows a customer to take or return a loan.
    /// </summary>
    public partial class Loans : Window
    {
        private Customer _customer;
        private Accounts _accounts;
        private LoansDB loansDB;
        private Loan existingLoan = new Loan();

        /// <summary>
        /// Constructor - initializes the window with customer and account details and shows existing loan info if applicable.
        /// </summary>
        public Loans(Customer cas, Accounts account)
        {
            InitializeComponent();
            _customer = cas;
            _accounts = account;

            try
            {
                loansDB = LoansDB.GetInstance();
                existingLoan = loansDB.GetLoanByID(cas.CustomerID);

                AccountID.Content = account.AcountID;
                CURRENTDATE.Content = DateTime.Now.ToShortDateString();
                ReturnDate.Content = DateTime.Now.AddDays(30).ToShortDateString();

                if (existingLoan != null)
                {
                    TotalDueText.Content = $"₪{existingLoan.ReturnAmount}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading loan information: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Takes a new loan if the customer doesn't already have one.
        /// Validates input, updates account balance, saves loan to DB.
        /// </summary>
        private void loan_money(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(loanAmount.Text))
                {
                    MessageBox.Show("All fields are required.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(loanAmount.Text, out double amount) || amount <= 0)
                {
                    MessageBox.Show("Invalid Amount", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (loansDB.GetLoansList().Any(ln => ln.operationID == _customer.CustomerID))
                {
                    MessageBox.Show("You have already taken a loan. Please wait for the return date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                AccountDB gf = AccountDB.GetInstance();
                Loan f = new Loan(_customer.CustomerID, amount, _accounts.AcountID);

                // FIX: save the loan first and only then give the money; if giving the money fails the loan is removed
                // (before, the balance was changed first, so a failed save left free money in the account).
                f.Save2DB();
                try
                {
                    _accounts.Balance = gf.AdjustBalance(_accounts.AcountID, amount);
                }
                catch
                {
                    loansDB.DeleteRowByID(f.operationID);
                    throw;
                }

                MessageBox.Show("Loan successfully granted", "Success!", MessageBoxButton.OK, MessageBoxImage.Information);

                existingLoan = loansDB.GetLoanByID(_customer.CustomerID);
                TotalDueText.Content = $"₪{existingLoan.ReturnAmount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while processing the loan: {ex.Message}", "Loan Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles returning (repaying) a loan partially or fully.
        /// Updates loan record or deletes it if fully paid.
        /// </summary>
        private void Return_Loan(object sender, RoutedEventArgs e)
        {
            try
            {
                Loan existingLoan = loansDB.GetLoanByID(_customer.CustomerID);

                if (string.IsNullOrWhiteSpace(ReturnAmountBox.Text) ||
                    !double.TryParse(ReturnAmountBox.Text, out double returnAmount) ||
                    returnAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid return amount.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (existingLoan == null)
                {
                    MessageBox.Show("No active loan to return.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (returnAmount > existingLoan.ReturnAmount)
                {
                    MessageBox.Show("Return amount exceeds total due!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (AccountDB.GetInstance().GetAccountsByID(_accounts.AcountID).Balance < returnAmount)
                {
                    MessageBox.Show("Insufficient balance to return the loan.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                returnAmount = Math.Round(returnAmount, 2);

                AccountDB gf = AccountDB.GetInstance();
                double newBalance = gf.AdjustBalance(_accounts.AcountID, -returnAmount);   // throws if there is not enough money

                // FIX: round, so floating point leftovers (0.0000001) do not keep a "paid" loan alive
                double remaining = Math.Round(existingLoan.ReturnAmount - returnAmount, 2);

                try
                {
                    if (remaining <= 0)
                    {
                        loansDB.DeleteRowByID(_customer.CustomerID);
                    }
                    else
                    {
                        existingLoan.ReturnAmount = remaining;
                        loansDB.UpdateLoan(existingLoan);
                    }
                }
                catch
                {
                    gf.AdjustBalance(_accounts.AcountID, returnAmount, true);   // give the money back
                    throw;
                }

                _accounts.Balance = newBalance;

                if (remaining <= 0)
                {
                    TotalDueText.Content = "No Active Loan";
                    MessageBox.Show("Loan fully returned!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    TotalDueText.Content = $"₪{remaining}";
                    MessageBox.Show($"Partial payment successful! Remaining debt: ₪{remaining}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while returning the loan: {ex.Message}", "Loan Return Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigates back to the Welcome window.
        /// </summary>
        private void BackWin(object sender, RoutedEventArgs e)
        {
            try
            {
                Welcome ob = new Welcome(_customer, _accounts);
                ob.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while navigating: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
