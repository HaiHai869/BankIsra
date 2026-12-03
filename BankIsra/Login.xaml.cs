using BankIsra.View;
using System;
using System.Windows;
using BankIsra.DB;
using BankIsra.Models;
using System.Collections.Generic;
using System.Linq;
using BankIsra.Utilities;

namespace BankIsra
{
    public partial class Login : Window
    {
        // Constructor to initialize the login window
        public Login()
        {
            InitializeComponent();
            Update();
        }

        // Action to switch to the registration window
        private void Register1(object sender, RoutedEventArgs e)
        {
            Register objRegister = new Register();
            objRegister.Show(); // Show the registration window
            this.Close(); // FIX: Close (not Hide) so hidden windows do not pile up and keep the program running
        }

        // Action to handle user login
        private void Login1(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if the entered credentials are "Admin"
                if (ID.Text == "Admin" && AccountID.Text == "Admin" && Pass.Password == "Admin")
                {
                    MessageBox.Show("Welcome, Admin!", "Access Granted", MessageBoxButton.OK, MessageBoxImage.Information);
                    AdminLogin adminWindow = new AdminLogin();
                    adminWindow.Show(); // Show the admin window
                    this.Close();
                    return;
                }

                // Get the values entered in the ID and Account ID fields
                string enteredID = ID.Text.Trim();
                string enteredAccountID = AccountID.Text.Trim();

                // Check if all fields are filled in correctly
                if (string.IsNullOrWhiteSpace(enteredID) || string.IsNullOrWhiteSpace(enteredAccountID) || string.IsNullOrEmpty(Pass.Password))
                {
                    MessageBox.Show("All fields are required. Please fill them in.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Check if the entered ID is a valid integer
                if (!int.TryParse(enteredID, out int customerID))
                {
                    MessageBox.Show("Invalid ID format. Please enter numbers only.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Retrieve customer data from the database
                CustomerDB customerDB = CustomerDB.GetInstance();
                Customer n = customerDB.GetCustomerByID(customerID);

               
                if (n == null)
                {
                    MessageBox.Show("The ID is incorrect. Please check your details and try again.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string pass = Pass.Password;
                if (!HashUtil.VerifyPassword(pass, n.Pass))
                {
                    MessageBox.Show("Incorrect password. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Retrieve account details for the entered customer ID
                List<Accounts> acc = customerDB.GetAccountIDsByCustomerID(customerID);
                Accounts se = acc?.Find(a => string.Equals(a.AcountID, enteredAccountID, StringComparison.OrdinalIgnoreCase));

                // Check if the account details are invalid
                if (acc == null || se == null)
                {
                    MessageBox.Show("The Account ID is incorrect. Please check your details and try again.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // If login is successful, show a welcome message and navigate to the main window
                MessageBox.Show($"Welcome, {n.FullName}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                Welcome mainWindow = new Welcome(n, se);
                mainWindow.Show(); // Show the main window
                this.Close();
            }
            catch (Exception ex)
            {
                // Display an error message in case of an unexpected error
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Method to update data from the database (e.g., loan repayments and saving plans)
        public void Update()
        {
            try
            {
                // Retrieve loan data from the database
                LoansDB loansDB = LoansDB.GetInstance();
                List<Loan> loans = loansDB.GetLoansList().ToList(); // copy: we delete rows while looping
                AccountDB accountDB = AccountDB.GetInstance();

                // If there are loans, update the account balances
                if (loans != null && loans.Count > 0)
                {
                    foreach (Loan loan in loans)
                    {
                        // If the loan return date has passed
                        if (loan.ReturnDate <= DateTime.Today)
                        {
                            // Retrieve the borrower's account
                            Accounts account = accountDB.GetAccountsByID(loan.ToAccount);
                            if (account != null)
                            {
                                // Update the account balance
                                // The balance may become negative here (the customer did not repay) - that is intended
                                accountDB.AdjustBalance(account.AcountID, -loan.ReturnAmount, true);
                                // Delete the loan from the database
                                loansDB.DeleteRowByID(loan.operationID);
                            }
                        }
                    }
                }

                // Retrieve saving plans data
                SavingPlansDB savingPlansDB = SavingPlansDB.GetInstance();
                List<SavingPlans> savingPlans = savingPlansDB.GetSavingPlansList().ToList(); // copy: we delete rows while looping

                // If there are saving plans, update the account balances
                if (savingPlans != null && savingPlans.Count > 0)
                {
                    foreach (SavingPlans plan in savingPlans)
                    {
                        // If the saving plan's return time has passed
                        if (plan.ReturnTime <= DateTime.Today)
                        {
                            // Retrieve the account of the saving plan holder
                            Accounts account = accountDB.GetAccountsByID(plan.AccountID);
                            if (account != null)
                            {
                                // Update the account balance
                                accountDB.AdjustBalance(account.AcountID, plan.WorthAmount, true);
                                // Delete the saving plan from the database
                                savingPlansDB.DeleteRowByPlanID(plan.PlanID, plan.AccountID);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Display an error message if something goes wrong during the update
                MessageBox.Show($"Error occurred during the update process: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
