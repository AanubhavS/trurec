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
using System.Windows.Shapes;


namespace TruHubApp
{
    /// <summary>
    /// Interaction logic for test.xaml
    /// </summary>
    public partial class test : Page
    {
        public test(string pageName, string lblText = "")
        {
            InitializeComponent();
          
            SetLabelColors(pageName);
            lblUserName.Content = lblText;
        }

        private void AccountClick(object sender, MouseButtonEventArgs e)
        {
            
           
            Window.GetWindow(this).Hide();
        }

        private void ManageClick(object sender, MouseButtonEventArgs e)
        {
            
            Window.GetWindow(this).Hide();
        }

        private void DashboardClick(object sender, MouseButtonEventArgs e)
        {
          
         

            Window.GetWindow(this).Hide();
        }
        

        private void LogoutClick(object sender, RoutedEventArgs e)
        {
          
        }
        private void SetLabelColors(string pageName)
        {
         
           
        }

      
    }
}
