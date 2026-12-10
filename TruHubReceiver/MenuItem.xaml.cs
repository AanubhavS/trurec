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
using TruHubReceiver.Common;

namespace TruHubReceiver
{
	/// <summary>
	/// Interaction logic for MenuItem.xaml
	/// </summary>
	public partial class MenuItem : Page
	{
		public MenuItem(string pageName)
		{
			InitializeComponent();
			string userName = UserSession.Instance.UserName;
			lblUserName.Content = userName;
		}

		private void DashboardClick(object sender, MouseButtonEventArgs e)
		{
			LivePage livePage = new LivePage();
			Application.Current.MainWindow = livePage;
			livePage.Show();


			Window.GetWindow(this).Hide();
		}

		private void AccountClick(object sender, MouseButtonEventArgs e)
		{
			SerialCom serialCom = new SerialCom();
			serialCom.Show();
			Application.Current.MainWindow = serialCom;
			Window.GetWindow(this).Hide();
		}
		private void LogoutClick(object sender, RoutedEventArgs e)
		{
			if (NetWorkConnectivityStatus.IsInternetAvailable())
			{
				UserSession.Instance.Reset();
				App.LogoutAndRestart();
			}

			else
			{

				MessageBox.Show("No Active Internet Connection", "Warning");
			}
		}
	}
}
