using BankIsra.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// <summary>
    /// Interaction logic for CA.xaml
    /// </summary>
    public partial class CustomerAccountDisplay: Page
    {
        public CustomerAccountDisplay()
        {
            InitializeComponent();
            DataAccessLayer dal=DataAccessLayer.GetInstance();
            CA1.ItemsSource = dal.GetTable("CustomerAccounts").DefaultView;
        }
    }
}
