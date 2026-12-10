using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Threading;
using System.Timers;
using System.Windows;
using TruHubReceiver.Business;

namespace TruHubReceiver
{

	
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : Application
    {
        private static string applicationName = "TruHubReceiver";
        private static Mutex _mutex;
		private System.Timers.Timer? _backgroundScheduledServiceTimer;
		private int UserId;
		private ConnectService connectService = new ConnectService();
		private dynamic _previousChannel;


        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Terminate all running instances of the application
            CloseAllExistingInstances();

            // Initialize the main window
            

            // Show the main window

        }


        private static void CloseAllExistingInstances()
        {
            // Get all processes with the same name as the application
            Process[] processes = Process.GetProcessesByName(applicationName);

            foreach (var process in processes)
            {
                try
                {
                    // Skip the current process (we don't want to kill the one we're running)
                    if (process.Id != Process.GetCurrentProcess().Id)
                    {
                        process.Kill();  // Kill the process
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exception that may occur while killing the process
                    // Log or handle as needed
                    Console.WriteLine($"Error killing process {process.ProcessName}: {ex.Message}");
                }
            }
        }
        public static void LogoutAndRestart()
		{
			try
			{
				// Release the mutex and set it to null
				_mutex?.ReleaseMutex();
				_mutex = null;

				// Close all other windows except the main login window
				foreach (Window window in Application.Current.Windows)
				{
					if (!(window is Login)) 
					{
						window.Close();
					}
				}

				// Open the login screen
				var loginWindow = new Login(); 
				loginWindow.Show();

				// Optional: Set the login window as the application's main window
				Application.Current.MainWindow = loginWindow;
			}
			catch (Exception ex)
			{
				// Log any errors
				Console.WriteLine($"Error during logout: {ex.Message}");
			}
		}
		public async void StartSchudledBackgroundService(int userId)
		{
			UserId = userId;
			await GetScheduleData(UserId);
			//_backgroundScheduledServiceTimer = new System.Timers.Timer((60000));
			//_backgroundScheduledServiceTimer.Elapsed += OnScheduledTimedEvent;
			//_backgroundScheduledServiceTimer.AutoReset = true;
			//_backgroundScheduledServiceTimer.Enabled = true;
            DateTime now = DateTime.Now;
            DateTime nextFullMinute = now.AddMinutes(1).AddSeconds(-now.Second).AddMilliseconds(-now.Millisecond);
            double firstInterval = (nextFullMinute - now).TotalMilliseconds;
			//MessageBox.Show(firstInterval.ToString());
            // Start a one-time timer for the first execution
            var initialTimer = new System.Timers.Timer(firstInterval);
            initialTimer.Elapsed += (sender, e) =>
            {
                initialTimer.Dispose(); // Dispose the initial timer
                OnScheduledTimedEvent(sender, e); // Call the event
                StartRepeatingTimer(); // Start the repeating timer
            };

            initialTimer.AutoReset = false;
            initialTimer.Enabled = true;

        }
        private void StartRepeatingTimer()
        {
            _backgroundScheduledServiceTimer = new System.Timers.Timer(60000); // 1 minute interval
            _backgroundScheduledServiceTimer.Elapsed += OnScheduledTimedEvent;
            _backgroundScheduledServiceTimer.AutoReset = true;
            _backgroundScheduledServiceTimer.Enabled = true;
        }
        private async void OnScheduledTimedEvent(Object source, ElapsedEventArgs e)
		{

			await GetScheduleData(UserId);

		}

		public async Task GetScheduleData(int UserId)
		{

				if (UserSession.Instance != null)
			{
				string? Token = UserSession.Instance.Token;
				var response = await connectService.GetScheduleData(UserId, Token);

				try
				{
					if (response != null)
					{
						if (_previousChannel == null || _previousChannel.Details.ID != response.Details.ID)
						{
							_previousChannel = response;

							// Updating UI (Ensure UI updates on the main thread)
							Application.Current.Dispatcher.Invoke(() =>
							{
								if (Application.Current.Windows.OfType<LivePage>().FirstOrDefault() is LivePage livePage)
								{
									livePage.UpdateChannelUI(response);
								}
							});
						}
					}
					else
					{
						_previousChannel = null;

                        Application.Current.Dispatcher.Invoke(() =>
						{
							if (Application.Current.Windows.OfType<LivePage>().FirstOrDefault() is LivePage livePage)
							{
								livePage.UpdateNoResponse();
							}
						});
					}
				}
				catch (Exception Ex)
				{

					throw;
				}
			}

			/*End of task*/
		}

        protected override async void OnExit(ExitEventArgs e)
        {
			await Task.Delay(0);
            if (_backgroundScheduledServiceTimer != null)
            {
                _backgroundScheduledServiceTimer.Stop();
                _backgroundScheduledServiceTimer.Dispose();
            }
            _mutex?.ReleaseMutex();
            base.OnExit(e);
        }
    }
	
}
