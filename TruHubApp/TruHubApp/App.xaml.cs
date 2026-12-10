using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;

namespace TruHubApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static string applicationName = "TruHubApp";  // Use your actual application name
        private static bool isNewInstance;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Terminate all running instances of the application
            CloseAllExistingInstances();

            // Initialize the main window
            MainWindow mainWindow;

            // Check for arguments and handle them
            if (e.Args.Length > 0)
            {
                mainWindow = new MainWindow(e.Args);
            }
            else
            {
                mainWindow = new MainWindow();
            }

            // Show the main window
            
        }

        // Method to close all existing instances of the application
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
    }

}
