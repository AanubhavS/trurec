using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TruHubReceiver.Business;
using TruHubReceiver.Common;
using TruHubReceiver.Model;
namespace TruHubReceiver
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Login : Window
    {
        private bool _isPasswordVisible = false;
        
        public Login()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            if (NetWorkConnectivityStatus.IsInternetAvailable())
            {
                ShowLoader();
                btnLogin.IsEnabled = false;
                ConnectService connectService = new ConnectService();
                LoginModel loginModel = new LoginModel();
                loginModel.Email = txtEmail.Text;
                loginModel.Password = txtPassword.Password;
                string alertMsg = string.Empty;
                if (string.IsNullOrEmpty(loginModel.Email) || loginModel.Email == "Username/Email here.")
                    alertMsg = "User name is required";
                else if (string.IsNullOrEmpty(loginModel.Password) || loginModel.Password == "Password here.")
                    alertMsg = "Password is required";
                else if (loginModel.Email.Length > 250 || loginModel.Password.Length > 50)
                {
                    alertMsg = "Invalid login credentials";
                    txtEmail.Text = "";
                    txtPassword.Password = "";
                }
                if (!string.IsNullOrEmpty(alertMsg))
                {
                    HideLoader();
                    btnLogin.IsEnabled = true;
                    MessageBox.Show(alertMsg, "Warning");
                    return;
                }

                var response = await connectService.UserLoginAsync(loginModel);
                HideLoader();
                btnLogin.IsEnabled = true;
                if (response != null)
                {
                    if (response.StatusCode == 200)
                    {
                        UserSession.Instance.UserName = response.Details.Name;
                        UserSession.Instance.Token = response.Token;
                        UserSession.Instance.Password = loginModel.Password;
                        UserSession.Instance.Id = response.Details.Id;
                        UserSession.Instance.UserEmail = response.Details.UserEmail;

                        //if (response.Entity.LoginFrom == "User")
                        //{
                        //    UserSession.Instance.IsAdmin = false;
                        //}
                        //else
                        //{
                        //    UserSession.Instance.IsAdmin = true;
                        //}
                        ///*sync setting*/

                        //UserSession.Instance.syncApiResponse = connectService.GetUserSynchronizerAsync(response.Entity.Id, response.Token);

                        //if (RemeberMe.IsChecked == true)
                        //{
                        //    fileManager.SaveUserXml(loginModel.Email, loginModel.Password, useLocalAppData: true);

                        //}
                        //else
                        //{
                        //    fileManager.DeleteUserXml(true);
                        //}

                       
                        //currentApp.BackGroundServiceFolder();
                        LivePage livePage = new LivePage();
                        Application.Current.MainWindow = livePage;
						livePage.Show();
                        this.Hide();
                        //MessageBox.Show(response.Message, "Success");
                    }
                    else
                    {
                        MessageBox.Show(response.Message, "Warning");
                    }
                }
            }
            else
            {
                MessageBox.Show("No Active Internet Connection", "Warning");
                btnLogin.IsEnabled = true;
            }
        }

        private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeRestoreWindow_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        public async void LoginNow()
        {
            if (NetWorkConnectivityStatus.IsInternetAvailable())
            {
                ShowLoader();
                btnLogin.IsEnabled = false;
                ConnectService connectService = new ConnectService();
                LoginModel loginModel = new LoginModel();
                loginModel.Email = txtEmail.Text;
                loginModel.Password = txtPassword.Password;
                string alertMsg = string.Empty;
                if (string.IsNullOrEmpty(loginModel.Email) || loginModel.Email == "Username/Email here.")
                    alertMsg = "User name is required";
                else if (string.IsNullOrEmpty(loginModel.Password) || loginModel.Password == "Password here.")
                    alertMsg = "Password is required";
                else if (loginModel.Email.Length > 250 || loginModel.Password.Length > 50)
                {
                    alertMsg = "Invalid login credentials";
                    txtEmail.Text = "";
                    txtPassword.Password = "";
                }
                if (!string.IsNullOrEmpty(alertMsg))
                {
                    HideLoader();
                    btnLogin.IsEnabled = true;
                    MessageBox.Show(alertMsg, "Warning");
                    return;
                }

                var response = await connectService.UserLoginAsync(loginModel);
                HideLoader();
                btnLogin.IsEnabled = true;
                if (response != null)
                {
                    if (response.StatusCode == 200)
                    {
                        //UserSession.Instance.UserName = loginModel.Email;
                        //UserSession.Instance.Token = response.Token;
                        //UserSession.Instance.Password = loginModel.Password;
                        //UserSession.Instance.Id = response.Entity.Id;
                        //UserSession.Instance.RefreshInterval = response.Entity.RefreshInterval;
                        //if (response.Entity.LoginFrom == "User")
                        //{
                        //    UserSession.Instance.IsAdmin = false;
                        //}
                        //else
                        //{
                        //    UserSession.Instance.IsAdmin = true;
                        //}
                        ///*sync setting*/

                        //UserSession.Instance.syncApiResponse = connectService.GetUserSynchronizerAsync(response.Entity.Id, response.Token);

                        //if (RemeberMe.IsChecked == true)
                        //{
                        //    fileManager.SaveUserXml(loginModel.Email, loginModel.Password, useLocalAppData: true);

                        //}
                        //else
                        //{
                        //    fileManager.DeleteUserXml(true);
                        //}

                        //App currentApp = (App)Application.Current;
                        //if (UserSession.Instance.RefreshInterval != 0)
                        //{
                        //    currentApp.StartBackgroundService(loginModel.Email, UserSession.Instance.RefreshInterval);//Call the background services in interval
                        //}
                        //currentApp.StartSchudledBackgroundService(loginModel.Email);//Call the background services for scheduled
                        //currentApp.BackGroundServiceFolder();
                        //Dashboard dashboard = new Dashboard();
                        //Application.Current.MainWindow = dashboard;
                        //dashboard.Show();
                        //this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(response.Message, "Warning");
                    }
                }
            }
            else
            {
                MessageBox.Show("No Active Internet Connection", "Warning");
                btnLogin.IsEnabled = true;
            }
        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                LoginNow();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }

        }
        


        private void ShowLoader()
        {
            LoaderGrid.Visibility = Visibility.Visible;
            var loaderAnimation = (Storyboard)FindResource("LoaderStoryboard");
            if (loaderAnimation != null)
            {
                loaderAnimation.Begin();
            }
        }

        private void HideLoader()
        {
            var loaderAnimation = (Storyboard)FindResource("LoaderStoryboard");
            if (loaderAnimation != null)
            {
                loaderAnimation.Stop();
            }
            LoaderGrid.Visibility = Visibility.Collapsed;
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {

            if (txtPasswordText.Text != "Password here.")
            {
                if (txtPasswordText.Visibility == Visibility.Collapsed)
                {

                    txtPasswordText.Text = txtPassword.Password;
                    txtPasswordText.Visibility = Visibility.Visible;
                    ToggleImage.Source = new BitmapImage(new Uri("pack://application:,,,/TruHubReceiver;component/Resources/Images/eye_on.png"));
                }
                else
                {

                    txtPassword.Password = txtPasswordText.Text;
                    txtPasswordText.Visibility = Visibility.Collapsed;
                    ToggleImage.Source = new BitmapImage(new Uri("pack://application:,,,/TruHubReceiver;component/Resources/Images/eye_off.png"));
                }
            }

        }
        private void txtPasswordText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPasswordText.Visibility == Visibility.Visible)
            {
                txtPassword.Password = txtPasswordText.Text;
            }
        }

        private void txtEmail_MouseEnter(object sender, MouseEventArgs e)
        {
        }
        private void txtEmail_MouseLeave(object sender, MouseEventArgs e)
        {

        }
        private void TextBlock_MouseEnter(object sender, MouseEventArgs e)
        {

        }

        private void txtEmail_FocusableChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void txtEmail_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtEmail.Text == "Username/Email here.")
            {
                txtEmail.Text = "";
                txtEmail.Foreground = Brushes.White;
            }
        }

        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtEmail.Text == "")
            {
                txtEmail.Text = "Username/Email here.";
                txtEmail.Foreground = SystemColors.ActiveBorderBrush;
            }
        }
        private void TextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (NetWorkConnectivityStatus.IsInternetAvailable())
            {
                //if (forgotPassWindow == null || !forgotPassWindow.IsVisible)
                //{
                //    forgotPassWindow = new ForgotPassword();

                //    forgotPassWindow.WindowState = WindowState.Normal;
                //    forgotPassWindow.Show();
                //}
                //else
                //{

                //    forgotPassWindow.Activate();
                //}
            }

            else
            {
                MessageBox.Show("No Active Internet Connection", "Warning");
            }



        }

        private void txtPasswordText_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtPasswordText.Text == "Password here.")
            {
                txtPasswordText.Text = "";
                txtPasswordText.Foreground = Brushes.White;
            }
        }

        private void txtPasswordText_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPasswordText.Text))
            {
                txtPasswordText.Text = "Password here.";
                txtPasswordText.Foreground = SystemColors.ActiveBorderBrush;
            }
            else
            {
                txtPassword.Password = txtPasswordText.Text;
            }
        }
    }
}