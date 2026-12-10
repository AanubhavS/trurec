using System.Windows;
using TruHubReceiver.Model;
namespace TruHubReceiver.Business
{
    public class ConnectService
    {

        public static string baseUrl = "https://api.trucastserver.com/";
        //public static string baseUrl = "https://localhost:7022/";
        //public static string baseUrl = "https://trukastapps.augursapps.com/";


        public async Task UserLogin(LoginModel login)
        {
            try
            {
                MessageBox.Show("Login");
                var client = new ConnectivityApiClient(baseUrl);
                var response = await client.AdminLoginAsync(login.Email, login.Password, "user");
				MessageBox.Show(response.Message);
				Console.WriteLine(response);
            }
            catch (Exception ex)
            {
                throw new Exception("Error occured while executing Process :" + ex.Message);
            }
        }
        public async Task<ApiResponse> UserLoginAsync(LoginModel login)
        {
            try
            {
                var client = new ConnectivityApiClient(baseUrl);
                var response = await client.AdminLoginAsync(login.Email, login.Password, "user");
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occured while executing Process :" + ex.Message);
            }
        }
		public async Task<dynamic> GetScheduleData(int userId, string Token)
		{
			try
			{
				var client = new ConnectivityApiClient(baseUrl);
				var response = await client.GetChannelByUser(userId, Token);
				return response;
			}
			catch (Exception ex)
			{
				throw new Exception("Error occured while executing Process :" + ex.Message);
			}
		}

	}

}
