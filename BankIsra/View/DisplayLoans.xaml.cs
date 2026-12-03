using BankIsra.DAL;
using BankIsra.DB;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankIsra.Models;

namespace BankIsra.View
{
    /// <summary>
    /// Interaction logic for DisplayLoans.xaml.
    /// This page allows the admin to view all loans and approve new loan requests.
    /// </summary>
    public partial class DisplayLoans : Page
    {
        /// <summary>
        /// Constructor that initializes the loan display table.
        /// </summary>
        public DisplayLoans()
        {
            InitializeComponent();
            try
            {
                DataAccessLayer dal = DataAccessLayer.GetInstance();
                LoanDis.ItemsSource = dal.GetTable("Loans").DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading loan data: {ex.Message}", "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Event handler for loan approval button click.
        /// Validates input, checks for existing loan, and creates a new loan if eligible.
        /// </summary>
        private void loanClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(AccountID.Text) || string.IsNullOrEmpty(amountto.Text))
                {
                    MessageBox.Show("Please enter both Account ID and Loan Amount.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                AccountDB accountDB = AccountDB.GetInstance();
                Accounts account = accountDB.GetAccountsList().Find(a => a.AcountID == AccountID.Text);

                if (account == null)
                {
                    MessageBox.Show("No account found with the provided ID.", "Account Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(amountto.Text, out double amount) || amount <= 0 || double.IsInfinity(amount))
                {
                    MessageBox.Show("Loan amount must be a positive number.", "Invalid Amount", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Customer customer = accountDB.GetCustomerByAccountID(AccountID.Text);
                LoansDB loansDB = LoansDB.GetInstance();

                if (loansDB.GetLoansList().Any(l => l.operationID == customer.CustomerID))
                {
                    MessageBox.Show("This customer already has an active loan.", "Loan Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Loan newLoan = new Loan(customer.CustomerID, amount, account.AcountID);
                newLoan.Save2DB();

                // FIX: the admin approval created a debt but never gave the money to the account
                try
                {
                    accountDB.AdjustBalance(account.AcountID, amount);
                }
                catch
                {
                    loansDB.DeleteRowByID(newLoan.operationID);
                    throw;
                }

                MessageBox.Show("Loan was approved successfully by the administrator.", "Loan Approved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while approving the loan: {ex.Message}", "Processing Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
