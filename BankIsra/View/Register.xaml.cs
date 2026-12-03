using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using WpfValidation;

namespace BankIsra.View
{
    public partial class Register : Window
    {
       private Customer d;
        public Register() 
        {
            InitializeComponent();
            d = new Customer();
            this.DataContext = d;
        }

        private void Register1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UserID.Text) || string.IsNullOrWhiteSpace(Email.Text) ||
                    string.IsNullOrWhiteSpace(FullName.Text) || string.IsNullOrWhiteSpace(Pass.Text)||string.IsNullOrEmpty(UsrGender.Text))
                {
                    MessageBox.Show("All fields must be filled out.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }                           
                if (Validation.GetHasError((Email)))
                {
                    MessageBox.Show("Invalid email format.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (Validation.GetHasError(UserID))
                {
                    MessageBox.Show("Invalid Customer ID. It must be a 9-digit number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if(Validation.GetHasError(Pass))
                {
                    MessageBox.Show("Wrong password. It must be at least 6 characters long and contain at least 2 letters.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (!int.TryParse(UserID.Text, out int customerId))
                {
                    MessageBox.Show("Invalid Customer ID. It must be a 9-digit number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                CustomerDB customerDb = CustomerDB.GetInstance();
                if (customerDb.GetCustomerByID(customerId) != null)
                {
                    MessageBox.Show("This customer already exists in the system.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                Accounts account = new Accounts();
                string displayGender = UsrGender.Text;         
                var converter = new GenderConverter();
                string storedGender = converter.ConvertBack(displayGender, null, null, null)?.ToString();

                Customer newCustomer = new Customer(customerId, FullName.Text, Email.Text,Pass.Text, storedGender);
                CustomerAccount ca = new CustomerAccount(account,newCustomer);
                bool customerSaved = false, accountSaved = false;
                try
                {
                    newCustomer.Save2DB();
                    customerSaved = true;
                    account.Save2DB();
                    accountSaved = true;
                    ca.Save2DB();
                }
                catch (Exception ex)
                {
                    // FIX: roll back what was already saved, otherwise a customer without an account stays in the
                    // database and can never register again ("customer already exists") nor log in.
                    try
                    {
                        if (accountSaved) AccountDB.GetInstance().DeleteRowByID(account.AcountID);
                        if (customerSaved) customerDb.DeleteRowByID(newCustomer.CustomerID);
                    }
                    catch { /* best effort */ }

                    MessageBox.Show($"An error occurred while saving the account: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
              
                MessageBox.Show($"User registered successfully!\n AccountID: {account.AcountID}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                Login mainWindow = new Login();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Login1(object sender, RoutedEventArgs e)
        {
            Login ob = new Login();
            ob.Show();
            this.Close();
        }

       
    }
}