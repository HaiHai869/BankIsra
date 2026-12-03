
using System.Windows;
namespace BankIsra.View
{
   
    public partial class AdminLogin : Window
    {
        public AdminLogin()
        {
            InitializeComponent();
        }
        private void Customer(object sender, RoutedEventArgs e)
        {
            Display.Navigate(new DisplayCustomers());
        }
       
        private void Accounts(object sender, RoutedEventArgs e)
        {
            Display.Navigate(new DisplayAccounts());
        }

        private void DisplaySavePlans(object sender, RoutedEventArgs e)
        {
            Display.Navigate(new SavingPlanDisplay());  
        }

        private void DisplayLoans(object sender, RoutedEventArgs e)
        {
            Display.Navigate(new DisplayLoans());
        }

        private void CustomerAccounts(object sender, RoutedEventArgs e)
        {
            Display.Navigate(new CustomerAccountDisplay());
        }
    }
}
