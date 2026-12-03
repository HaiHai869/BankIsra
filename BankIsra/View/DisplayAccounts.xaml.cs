using BankIsra.DAL;
using BankIsra.DB;
using BankIsra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BankIsra.View
{
   
    public partial class DisplayAccounts : Page
    {
   
        public DisplayAccounts()
        {
            InitializeComponent();
            DataAccessLayer dal = DataAccessLayer.GetInstance();
            DisplayAccounts1.ItemsSource = dal.GetTable("Accounts").DefaultView;
           
            
        } 
    }
}
