using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace BankIsra.View
{
   
    public partial class AddAccount : Window
    {
        // Private field to hold the current customer
        private Customer _customer;

        // Private field to hold the current account
        private Accounts _account;

        /// <summary>
        /// Constructor for initializing the AddAccount window.
        /// </summary>
        /// <param name="a">The customer currently using the system.</param>
        /// <param name="account">The active account of the customer.</param>
        public AddAccount(Customer a, Accounts account)
        {
            try
            {
                // Assigns the provided customer to the local field
                _customer = a;

                // Initializes all UI components
                InitializeComponent();

                // Populates the account selector dropdown
                PopulateAccountSelector();

                // Assigns the provided account to the local field
                _account = account;
            }
            catch (Exception ex)
            {
                // Displays an error message if initialization fails
                MessageBox.Show($"Failed to initialize AddAccount window: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Loads all accounts of the customer into the ComboBox selector.
        /// </summary>
        private void PopulateAccountSelector()
        {
            try
            {
                // Clears existing items from the ComboBox
                AccountSelector.Items.Clear();

                // Retrieves a singleton instance of the AccountDB
                AccountDB accountDB = AccountDB.GetInstance();

                // Retrieves all accounts associated with the current customer's ID
                List<Accounts> accounts = accountDB.GetAccountsByCustomerID(_customer.CustomerID);

                // Iterates through each account and adds it to the ComboBox
                foreach (var account in accounts)
                {
                    AccountSelector.Items.Add(new ComboBoxItem
                    {
                        // Sets the text shown in the dropdown
                        Content = account.AcountID,

                        // Attaches the account object for later reference
                        Tag = account
                    });
                }

                // Automatically selects the first item in the ComboBox
                AccountSelector.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                // Displays an error message if loading fails
                MessageBox.Show($"Error loading accounts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Event handler for adding a new account to the customer.
        /// Validates input and adds a new account if the customer exists.
        /// </summary>
        private void AddAccount_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Checks if the Customer ID textbox is empty or whitespace
                if (string.IsNullOrWhiteSpace(CustomerIDTextBox.Text))
                {
                    MessageBox.Show("Please enter a Customer ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Validates that the entered Customer ID is numeric
                if (!int.TryParse(CustomerIDTextBox.Text, out int customerID))
                {
                    MessageBox.Show("Invalid ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Validates that the Customer ID is exactly 9 digits
                if (!Regex.IsMatch(CustomerIDTextBox.Text, @"^\d{9}$"))
                {
                    MessageBox.Show("Customer ID must be exactly 9 digits.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX (security): a logged-in customer could create accounts for ANY customer ID.
                if (customerID != _customer.CustomerID)
                {
                    MessageBox.Show("You can only add accounts to your own customer ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Gets the instance of AccountDB
                AccountDB h = AccountDB.GetInstance();

                // Retrieves the list of accounts for the given customer ID
                List<Accounts> k = h.GetAccountsByCustomerID(customerID);

                // Checks if the customer already has the maximum number of accounts (5)
                if (k.Count >= 5)
                {
                    MessageBox.Show("You can create a maximum of five invoices..", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Gets the singleton instance of the CustomerDB
                CustomerDB customerDB = CustomerDB.GetInstance();

                // Retrieves the customer by ID
                Customer customer = customerDB.GetCustomerByID(customerID);

                // Validates that the customer exists
                if (customer == null)
                {
                    MessageBox.Show($"No customer found with ID {customerID}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Creates a new account instance
                Accounts newAccount = new Accounts();

                // Saves the new account to the database
                newAccount.Save2DB();

                // Associates the new account with the customer
                CustomerAccount mn = new CustomerAccount(newAccount, customer);

                // Saves the relationship to the database
                try
                {
                    mn.Save2DB();
                }
                catch
                {
                    // FIX: do not leave an account that belongs to nobody
                    h.DeleteRowByID(newAccount.AcountID);
                    throw;
                }

                // Notifies the user of success
                MessageBox.Show("Account added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Refreshes the account list in the UI
                PopulateAccountSelector();
            }
            catch (Exception ex)
            {
                // Displays a generic error message if something goes wrong
                MessageBox.Show($"An error occurred: {ex.Message}", "Add Account Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Event handler for removing a selected account.
        /// Checks whether the account is active with balance, loans, or savings before deletion.
        /// </summary>
        private void RemoveAccount_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Checks if an account is selected
                if (AccountSelector.SelectedItem == null)
                {
                    MessageBox.Show("Please select an account to remove.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Gets savings and loans associated with the customer
                SavingPlansDB l = SavingPlansDB.GetInstance();
                var g = l.GetSavingPlansByCustomerID(_customer.CustomerID);

                LoansDB y = LoansDB.GetInstance();
                var selectedItem = (ComboBoxItem)AccountSelector.SelectedItem;
                var account = (Accounts)selectedItem.Tag;
                // FIX: take the balance that is in the database now, not the copy stored in the ComboBox
                account = AccountDB.GetInstance().GetAccountsByID(account.AcountID) ?? account;
                var loansForAccount = y.GetLoansByAccountID(account.AcountID);

                // Prevents deletion if account has balance, savings, or loans
                if (account.Balance != 0 || g.Any(b => b.AccountID == account.AcountID) || loansForAccount.Count > 0)
                {
                    MessageBox.Show("You can't delete this account because it is active in the bank.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Gets all accounts of the customer
                CustomerAccountDB nm = CustomerAccountDB.GetInstance();
                AccountDB accountDB = AccountDB.GetInstance();
                List<Accounts> gj = accountDB.GetAccountsByCustomerID(_customer.CustomerID);

                MessageBoxResult d = MessageBoxResult.None;

                // If this is the last account, warn user of total deletion
                if (gj.Count() == 1)
                {
                    d = MessageBox.Show(
                        "This is your last account in the system. By deleting it, you will be deleted from the system. Do you want to continue?",
                        "Notice",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    // Cancels operation if user says No
                    if (d == MessageBoxResult.No)
                    {
                        return;
                    }
                    else
                    {
                        // Deletes account, customer-account link, and customer
                        nm.DeleteRowByAccountID(account.AcountID);
                        accountDB.DeleteRowByID(account.AcountID);
                        CustomerDB k = CustomerDB.GetInstance();
                        k.DeleteRowByID(_customer.CustomerID);

                        // Returns user to login window
                        Login on = new Login();
                        on.Show();
                        this.Close();
                        return;
                    }
                }

                // Deletes account and its relationship to customer
                nm.DeleteRowByAccountID(account.AcountID);
                accountDB.DeleteRowByID(account.AcountID);

                // FIX: if the removed account was the one the user is working with, switch to another account of his,
                // otherwise "Back" opened the Welcome window with an account that no longer exists.
                if (_account != null && _account.AcountID == account.AcountID)
                {
                    _account = accountDB.GetAccountsByCustomerID(_customer.CustomerID).Find(x => true);
                }

                // Informs user of success and refreshes list
                MessageBox.Show("Account removed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                PopulateAccountSelector();
            }
            catch (Exception ex)
            {
                // Shows error if something went wrong
                MessageBox.Show($"An error occurred: {ex.Message}", "Remove Account Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigates the user back to the Welcome screen.
        /// </summary>
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Creates Welcome screen and hides current window
                Welcome on = new Welcome(_customer, _account);
                on.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                // Displays error if navigation fails
                MessageBox.Show($"Failed to go back to the welcome screen: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}