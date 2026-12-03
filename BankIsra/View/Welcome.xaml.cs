using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BankIsra.View
{
    /// <summary>
    /// Welcome page for the customer, displaying account details and providing navigation to various account-related features.
    /// </summary>
    public partial class Welcome : Window
    {
        public Customer _customer;
        public Accounts _accounts;

        /// <summary>
        /// Initializes the Welcome page with customer and account details.
        /// </summary>
        /// <param name="c">Customer object containing the customer's details.</param>
        /// <param name="a">Account object containing the account details.</param>
        public Welcome(Customer c, Accounts a)
        {
            InitializeComponent();
            _customer = c;

            // FIX: always show the balance that is stored in the database now (the object passed from another window may be old)
            _accounts = AccountDB.GetInstance().GetAccountsByID(a.AcountID)
                        ?? AccountDB.GetInstance().GetAccountsByCustomerID(c.CustomerID).Find(x => true)
                        ?? a;

            // Set customer name and account details in the UI
            CutomerName.Text = _customer.FullName;
            double balance = _accounts.Balance;
            accountid.Text = _accounts.AcountID;
            BalanceCustomer.Text = balance.ToString("F2") + "\u20AA"; // Format balance with currency symbol
            BalanceCustomer.Foreground = balance >= 0 ? Brushes.Green : Brushes.Red; // Color balance based on sign

            try
            {
                // Load account selector with available accounts
                PopulateAccountSelector();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing welcome page: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();  // Close the window if an error occurs during initialization
            }
        }

        /// <summary>
        /// Populates the account selector dropdown with the customer's accounts.
        /// </summary>
        private void PopulateAccountSelector()
        {
            try
            {
                // Fetch the accounts associated with the customer
                AccountDB accountDB = AccountDB.GetInstance();
                List<Accounts> accounts = accountDB.GetAccountsByCustomerID(_customer.CustomerID);

                // Clear the existing items in the account selector
                AccountSelector.Items.Clear();

                // Add the accounts to the selector
                foreach (var account in accounts)
                {
                    AccountSelector.Items.Add(new ComboBoxItem
                    {
                        Content = account.AcountID,
                        Tag = account  // Store the full account object in the Tag property for easy retrieval
                    });
                }

                // Pre-select the current account in the dropdown
                foreach (ComboBoxItem item in AccountSelector.Items)
                {
                    if (((Accounts)item.Tag).AcountID == _accounts.AcountID)
                    {
                        AccountSelector.SelectedItem = item;

                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Catch any exception and display an error message
                MessageBox.Show($"Error loading accounts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AccountSelector.IsEnabled = false;  // Disable the account selector if an error occurs
            }
        }

        /// <summary>
        /// Handles selection change in the account selector dropdown.
        /// </summary>
        private void AccountSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (AccountSelector.SelectedItem is ComboBoxItem selectedItem)
                {
                    // Update the current account based on the selected item
                    _accounts = (Accounts)selectedItem.Tag;

                    // Update the balance display
                    double balance = _accounts.Balance;
                    BalanceCustomer.Text = balance.ToString("F2") + "\u20AA";
                    BalanceCustomer.Foreground = balance >= 0 ? Brushes.Green : Brushes.Red;

                    
                    // Update the account ID display as well
                    accountid.Text = _accounts.AcountID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while selecting an account: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the transactions page when the 'Transactions' button is clicked.
        /// </summary>
        private void TradAction(object sender, RoutedEventArgs e)
        {
            try
            {
                DisplayTransactions obj = new DisplayTransactions(_customer, _accounts);
                obj.Show();  // Show the transactions window
                this.Close();  // FIX: Close instead of Hide (hidden windows kept piling up and kept the program alive)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to transactions: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the loans page when the 'Loans' button is clicked.
        /// </summary>
        private void Loans(object sender, RoutedEventArgs e)
        {
            try
            {
                Loans obj = new Loans(_customer, _accounts);
                obj.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to loans: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the savings plan page when the 'Savings Plan' button is clicked.
        /// </summary>
        private void SavingsPlan(object sender, RoutedEventArgs e)
        {
            try
            {
                CustomerSavingPlans obj = new CustomerSavingPlans(_customer, _accounts);
                obj.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to saving plans: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the 'Add Account' window when the 'Add Account' button is clicked.
        /// </summary>
        private void AddAccount_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AddAccount addAccountWindow = new AddAccount(_customer, _accounts);
                addAccountWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while opening the 'Add Account' window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
