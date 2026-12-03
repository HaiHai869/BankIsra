using BankIsra.DAL;
using BankIsra.DB;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankIsra.Models;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using WpfValidation;

namespace BankIsra.View
{
    public partial class DisplayCustomers : Page
    {
        private Customer customer;

        public DisplayCustomers()
        {
            InitializeComponent();
            try
            {              
                DataAccessLayer dal = DataAccessLayer.GetInstance();
                DisplayCustomers1.ItemsSource = dal.GetTable("Customers").DefaultView;
                customer = new Customer();
                this.DataContext= customer;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading customers: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void AddCustomer(object sender, RoutedEventArgs e)
        {
            try
            {            
                if (string.IsNullOrWhiteSpace(UserID.Text) || string.IsNullOrWhiteSpace(Pass.Text) ||
                    string.IsNullOrWhiteSpace(FullName.Text) || string.IsNullOrWhiteSpace(Email.Text)|| string.IsNullOrEmpty(genderComboBox.Text))
                {
                    MessageBox.Show("All fields must be filled out.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if(Validation.GetHasError(UserID))
                {
                    MessageBox.Show("Invalid ID.");
                    return;
                }
               if(Validation.GetHasError(FullName))
                {
                    MessageBox.Show("Invalid name");
                    return;
                }
               if(Validation.GetHasError(Pass))
                {
                    MessageBox.Show("Wrong Password.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }    
                CustomerDB db = CustomerDB.GetInstance();             
                if (db.GetCustomersList().Any(a => a.CustomerID == int.Parse(UserID.Text)))
                {
                    MessageBox.Show("Customer already exists.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
               
                if (Validation.GetHasError(Email))
                {
                    MessageBox.Show("Invalid email format.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string displayGender = genderComboBox.SelectedValue as string;
                var converter = new GenderConverter();
                string storedGender = converter.ConvertBack(displayGender, null, null, null)?.ToString();
                customer = new Customer(int.Parse(UserID.Text), FullName.Text, Email.Text, Pass.Text, storedGender);
                customer.Save2DB();

                // FIX: if the account or the link cannot be saved, undo what was saved (no customer without an account)
                Accounts a2 = new Accounts();
                bool accountSaved = false;
                try
                {
                    a2.Save2DB();
                    accountSaved = true;
                    CustomerAccount j = new CustomerAccount(a2, customer);
                    j.Save2DB();
                }
                catch
                {
                    try
                    {
                        if (accountSaved) AccountDB.GetInstance().DeleteRowByID(a2.AcountID);
                        db.DeleteRowByID(customer.CustomerID);
                    }
                    catch { /* best effort */ }
                    throw;
                }
                MessageBox.Show("Customer Added Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the customer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteID(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(CIDRemove.Text))
                {
                    MessageBox.Show("All fields are required.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int customerId;            
                if (!int.TryParse(CIDRemove.Text, out customerId))
                {
                    MessageBox.Show("Invalid Customer ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CustomerDB sa = CustomerDB.GetInstance();
            
                if (!sa.GetCustomersList().Any(b => b.CustomerID == customerId))
                {
                    MessageBox.Show("Customer does not exist.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                LoansDB u = LoansDB.GetInstance();
               
                if (u.GetLoansList().Any(n => n.operationID == customerId))
                {
                    MessageBox.Show("Customer has a debt.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                SavingPlansDB p = SavingPlansDB.GetInstance();
                if (p.GetSavingPlansList().Any(n => n.customerID == customerId))
                {
                    MessageBox.Show("Customer has a demoney in saving plans.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CustomerAccountDB a = CustomerAccountDB.GetInstance();
                AccountDB aa = AccountDB.GetInstance();
                List<Accounts> q = aa.GetAccountsByCustomerID(customerId);
                if (q.Any(g=>g.Balance!=0))
                {
                    MessageBox.Show("Customer has money or debt in his account.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                a.DeleteAllRowsByCustomerID(customerId);
              foreach(var ac in q)
                {
                    aa.DeleteRowByID(ac.AcountID);
                }
                CustomerDB j = CustomerDB.GetInstance();
                j.DeleteRowByID(customerId);
               
                MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deleting the customer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }      
    }
}
