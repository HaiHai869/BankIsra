using BankIsra.DAL;
using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace BankIsra.View
{
    public partial class PlansCustomerDisplay : Window
    {
        private Customer _customer;
        private Accounts _accounts;

        public PlansCustomerDisplay(Customer c, Accounts a)
        {
            InitializeComponent();
            _customer = c;
            _accounts = a;
            try
            {
               
                AdminSavingPlansDB b=AdminSavingPlansDB.GetInstance();
                List<AdminSavingPlans> g=b.GetAdminSavingPlansList();
                List < AdminSavingPlans > s= new List<AdminSavingPlans>();
                foreach (AdminSavingPlans pl in g)
                {
               if(pl.Time>DateTime.Today)
                        s.Add(pl);
                }
                Plans.ItemsSource = s;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the plans: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Join(object sender, RoutedEventArgs e)
        {
            try
            {                                
                if (string.IsNullOrEmpty(PlanID.Text) || string.IsNullOrEmpty(amount.Text))
                {
                    MessageBox.Show("All fields are required.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int pid;
                if (!int.TryParse(PlanID.Text, out pid))
                {
                    MessageBox.Show("Invalid PlanID.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                AdminSavingPlansDB da = AdminSavingPlansDB.GetInstance();
                AdminSavingPlans adminPlan = da.GetAdminSavingPlansByID(pid);
                if (adminPlan == null)
                {
                    MessageBox.Show("PlanID doesn't exist.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // FIX: the list only shows future plans, but a customer could still type the ID of an expired plan
                if (adminPlan.Time <= DateTime.Today)
                {
                    MessageBox.Show("This plan has already ended.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
              
                SavingPlansDB sa = SavingPlansDB.GetInstance();
                var plan = sa.GetSavingPlansList().Find(w => w.PlanID == pid && w.AccountID == _accounts.AcountID);
                if (plan != null)
                {
                    MessageBox.Show("Yore already in this plan with the same account", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                double money;
                if (!double.TryParse(amount.Text, out money) || money <= 0 || double.IsInfinity(money))
                {
                    MessageBox.Show("Invalid amount.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                money = Math.Round(money, 2);

                // FIX: the old code only checked "balance > 0", so a customer could invest more than he has.
                double newBalance;
                try
                {
                    newBalance = AccountDB.GetInstance().AdjustBalance(_accounts.AcountID, -money);
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show("You have insufficient funds for this plan.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    SavingPlans pl = new SavingPlans(pid, money, _customer.CustomerID, _accounts.AcountID);
                    pl.Save2DB();
                }
                catch
                {
                    AccountDB.GetInstance().AdjustBalance(_accounts.AcountID, money, true);   // give the money back
                    throw;
                }

                _accounts.Balance = newBalance;

                MessageBox.Show($"You have successfully joined Plan {PlanID.Text}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CustomerSavingPlans obj = new CustomerSavingPlans(_customer,_accounts);
                obj.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while navigating: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

