using BankIsra.DAL;
using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankIsra.DB;
using System.Data;

namespace BankIsra.View
{
    /// <summary>
    /// A page that displays and manages admin saving plans, allowing the admin to add and delete plans.
    /// </summary>
    public partial class SavingPlanDisplay : Page
    {
        private AdminSavingPlans asp;

        /// <summary>
        /// Constructor that initializes the page and loads the list of admin saving plans into the display.
        /// </summary>
        public SavingPlanDisplay()
        {
            InitializeComponent();
            DataAccessLayer dal = DataAccessLayer.GetInstance();
            DisplayPlans.ItemsSource = dal.GetTable("AdminSavingPlans").DefaultView;  // Loads all plans into the display grid
            asp = new AdminSavingPlans();  // Initializes a new AdminSavingPlan instance
            asp.Time = DateTime.Today;  // Sets the default time to today's date
            this.DataContext = asp;  // Sets the data context for binding
        }

        /// <summary>
        /// Adds a new saving plan to the database after validating the input.
        /// </summary>
        /// <param name="sender">The button that triggered the action.</param>
        /// <param name="e">The event arguments.</param>
        private void AddPlan(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrEmpty(Time2.Text) || string.IsNullOrEmpty(Profit.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Validate the date input
                DateTime we;
                if (Validation.GetHasError(Time2))
                {
                    MessageBox.Show("Invalid date format. Please enter a valid date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!DateTime.TryParse(Time2.Text, out we))
                {
                    MessageBox.Show("Invalid date. Please enter a valid date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Validate the profit input
                double earn;
                if (!double.TryParse(Profit.Text, out earn))
                {
                    MessageBox.Show("Invalid profit amount. Please enter a valid number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX: the old rule never checked the date (a plan in the past was paid out immediately) or the profit
                if (we.Date <= DateTime.Today)
                {
                    MessageBox.Show("The plan end date must be in the future.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (earn <= 0)
                {
                    MessageBox.Show("The profit must be greater than 0.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX: a NEW plan object for every plan (re-using the same object re-used the same PlanID)
                AdminSavingPlans newPlan = new AdminSavingPlans { Time = we, Profit = earn };
                newPlan.Save2DB();
                MessageBox.Show("Saving plan added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Catch any unexpected exceptions and show an error message
                MessageBox.Show($"An error occurred while adding the saving plan: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Deletes a saving plan from the database after validating the plan's ID.
        /// </summary>
        /// <param name="sender">The button that triggered the action.</param>
        /// <param name="e">The event arguments.</param>
        private void Delete(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate that the ID input field is filled
                if (string.IsNullOrEmpty(IdToRemove.Text))
                {
                    MessageBox.Show("Please provide a plan ID to remove.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Validate the ID input is a valid integer
                int idtr;
                if (!int.TryParse(IdToRemove.Text, out idtr))
                {
                    MessageBox.Show("Invalid ID format. Please enter a valid integer ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Get instances of the AdminSavingPlans and SavingPlans databases
                AdminSavingPlansDB b = AdminSavingPlansDB.GetInstance();
                SavingPlansDB c = SavingPlansDB.GetInstance();
                List<SavingPlans> v = c.GetSavingPlansList();

                // Parse the plan ID to remove
                int planIdToRemove = int.Parse(IdToRemove.Text);

                // Check if the plan exists in the admin saving plans database
                AdminSavingPlans planInAdminDB = b.GetAdminSavingPlansList().FirstOrDefault(a => a.PlanID == planIdToRemove);
                if (planInAdminDB == null)
                {
                    MessageBox.Show("The saving plan you are trying to delete does not exist.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Check if any customers are currently registered to the plan
                int planIdToDelete = planIdToRemove;         
                bool isPlanUsed = v.Any(p => p.PlanID == planIdToDelete);

                if (isPlanUsed)
                {
                    MessageBox.Show("This saving plan cannot be deleted because there are customers currently registered to it.",
                                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


                // If no customers are registered, delete the plan
                b.DeleteRowByID(planIdToRemove);
                MessageBox.Show("Saving plan deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (DBConcurrencyException ex)
            {
                // Handle database concurrency exceptions (e.g., if two users try to delete the same plan at the same time)
                MessageBox.Show($"Database concurrency error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                // Catch any other unexpected exceptions and show an error message
                MessageBox.Show($"An error occurred while deleting the plan: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

