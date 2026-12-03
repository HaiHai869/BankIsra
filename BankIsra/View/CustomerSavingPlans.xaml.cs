using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BankIsra.View
{
    /// <summary>
    /// Interaction logic for CustomerSavingPlans.xaml
    /// This window allows a customer to view and cancel their saving plans.
    /// </summary>
    public partial class CustomerSavingPlans : Window
    {
        private Customer _customer;
        private Accounts _account;

        /// <summary>
        /// Constructor that initializes the view with customer and account information,
        /// and populates the saving plans list specific to the customer.
        /// </summary>
        public CustomerSavingPlans(Customer customer, Accounts account)
        {
            try
            {
                InitializeComponent();
                _customer = customer;
                _account = account;

                // Load and filter the customer's saving plans
                SavingPlansDB savingPlansDB = SavingPlansDB.GetInstance();
                List<SavingPlans> savingPlans = savingPlansDB.GetSavingPlansList()
                    .Where(plan => plan.customerID == _customer.CustomerID)
                    .ToList();

                CustomerPlans.ItemsSource = savingPlans;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load saving plans: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // FIX: the grid was never refreshed after cancelling a plan
        private void RefreshPlans()
        {
            CustomerPlans.ItemsSource = SavingPlansDB.GetInstance().GetSavingPlansList()
                .Where(plan => plan.customerID == _customer.CustomerID)
                .ToList();
        }

        /// <summary>
        /// Handles the cancellation of a saving plan by its ID.
        /// </summary>
        private void CancelPlan(object sender, RoutedEventArgs e)
        {
            try
            {
                // Input validation
                if (string.IsNullOrWhiteSpace(IdToRemove.Text))
                {
                    MessageBox.Show("Please enter a Plan ID to cancel.", "Missing Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(IdToRemove.Text, out int planID) || planID <= 0)
                {
                    MessageBox.Show("The Plan ID must be a positive number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SavingPlansDB savingPlansDB = SavingPlansDB.GetInstance();
                var myPlans = savingPlansDB.GetSavingPlansList()
                    .Where(p => p.PlanID == planID && p.customerID == _customer.CustomerID)
                    .ToList();

                // The customer may be in the same plan with several accounts - prefer the account he is working with
                var plan = myPlans.Find(p => p.AccountID == _account.AcountID) ?? myPlans.FirstOrDefault();

                if (plan == null)
                {
                    MessageBox.Show("This Plan ID does not exist or does not belong to your account.", "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // FIX 1: the plan is deleted with the account it really belongs to (before it used the current account,
                //        which failed when the plan belonged to another account of the same customer).
                // FIX 2: the invested money is returned. Before, cancelling just deleted the plan and the money disappeared.
                AccountDB accountDB = AccountDB.GetInstance();
                double newBalance = accountDB.AdjustBalance(plan.AccountID, plan.Amount, true);
                try
                {
                    savingPlansDB.DeleteRowByPlanID(plan.PlanID, plan.AccountID);
                }
                catch
                {
                    accountDB.AdjustBalance(plan.AccountID, -plan.Amount, true);
                    throw;
                }

                if (plan.AccountID == _account.AcountID)
                    _account.Balance = newBalance;

                RefreshPlans();
                MessageBox.Show($"Your saving plan has been successfully cancelled and ₪{plan.Amount} was returned to account {plan.AccountID}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Input format error. Please ensure the Plan ID is numeric.", "Format Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while cancelling the plan: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigates to the display of all available saving plans for the customer.
        /// </summary>
        private void DisPlans(object sender, RoutedEventArgs e)
        {
            try
            {
                PlansCustomerDisplay plansWindow = new PlansCustomerDisplay(_customer, _account);
                plansWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to navigate to saving plans: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Navigates back to the welcome screen.
        /// </summary>
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Welcome welcomeWindow = new Welcome(_customer, _account);
                welcomeWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to return to the main screen: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
