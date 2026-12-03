using BankIsra.DAL;
using System;
using System.Linq;
using System.Windows;
using BankIsra.DB;
using BankIsra.Models;
using System.Collections.Generic;

namespace BankIsra.View
{
    /// <summary>
    /// Interaction logic for DisplayTransactions.xaml
    /// This window displays a customer's transactions and allows sending money to another account.
    /// </summary>
    public partial class DisplayTransactions : Window
    {
        private Transactions tr;
        public Accounts ac;
        public Customer cf;

        /// <summary>
        /// Constructor - Initializes the transaction window with user's account and displays past transactions.
        /// </summary>
        /// <param name="_customer">The customer currently logged in.</param>
        /// <param name="_account">The account associated with the customer.</param>
        public DisplayTransactions(Customer _customer, Accounts _account)
        {
            InitializeComponent();
            ac = _account;
            cf = _customer;

            try
            {
                FromAccount.Text = _account.AcountID;
                RefreshTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading account details: {ex.Message}", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Loads the transactions of the account (sent AND received, newest first) into the grid
        private void RefreshTransactions()
        {
            DisplayTrad.ItemsSource = TransactionsDB.GetInstance().GetTransactionsList()
                .Where(t => t.FromAccountID == ac.AcountID || t.ToAccountID == ac.AcountID)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }

        /// <summary>
        /// Handles sending a transaction from one account to another.
        /// Validates input, checks balances, performs transfer and updates database.
        /// </summary>
        private void SendTrad(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ToAccountID.Text) || string.IsNullOrEmpty(amountText.Text))
                {
                    MessageBox.Show("All fields are required.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(amountText.Text, out double amount) || amount <= 0 || double.IsInfinity(amount))
                {
                    MessageBox.Show("Please enter a valid positive amount to transfer.", "Invalid Amount", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                amount = Math.Round(amount, 2);

                AccountDB accountDB = AccountDB.GetInstance();
                Accounts target = accountDB.GetAccountsList().Find(d => string.Equals(d.AcountID, ToAccountID.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (target == null)
                {
                    MessageBox.Show("The target account does not exist.", "Account Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (target.AcountID == ac.AcountID)
                {
                    MessageBox.Show("You cannot transfer money to the same account.", "Invalid Transfer", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX: the old code only checked "balance > 0", so a customer with 10 could send 1000.
                // AdjustBalance checks the REAL balance in the database and throws if the money is not enough.
                double newBalance;
                try
                {
                    newBalance = accountDB.AdjustBalance(ac.AcountID, -amount);
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show("Insufficient funds for this transfer.", "Insufficient Funds", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX: money is moved first and the transaction record is saved last; if something fails the money is returned
                try
                {
                    accountDB.AdjustBalance(target.AcountID, amount);
                    try
                    {
                        tr = new Transactions(ac.AcountID, target.AcountID, amount);
                        tr.Save2DB();
                    }
                    catch
                    {
                        accountDB.AdjustBalance(target.AcountID, -amount, true);
                        throw;
                    }
                }
                catch
                {
                    accountDB.AdjustBalance(ac.AcountID, amount, true);
                    throw;
                }

                ac.Balance = newBalance;
                RefreshTransactions();

                MessageBox.Show("The transfer was completed successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during the transfer: {ex.Message}", "Transaction Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigates back to the Welcome screen for the logged-in customer.
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Welcome obj = new Welcome(cf, ac);
                obj.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while navigating: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}


