using System.Diagnostics;
using System.Windows;
using TruHubReceiver.Business;
using TruHubReceiver.Services;

namespace TruHubReceiver
{
	public partial class App : Application
	{
		private const string ApplicationName = "TruHubReceiver";
		private ScheduleService? _scheduleService;

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			CloseAllExistingInstances();

			// Main (visible) window band hone par app band ho; hidden Login window process ko zinda na rakhe.
			ShutdownMode = ShutdownMode.OnMainWindowClose;

			// Composition root: saari services yahin banti hain.
			var ui = new WpfUiDispatcher(Dispatcher);
			var dialog = new DialogService();
			var network = new NetworkService();
			var connectService = new ConnectService();
			var session = UserSession.Instance;
			_scheduleService = new ScheduleService(connectService, session, ui);

			var navigation = new NavigationService(dialog, network, ui, connectService, session, _scheduleService);
			navigation.ShowLogin();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			_scheduleService?.Stop();
			base.OnExit(e);
		}

		private static void CloseAllExistingInstances()
		{
			int currentId = Environment.ProcessId;
			foreach (var process in Process.GetProcessesByName(ApplicationName))
			{
				try
				{
					if (process.Id != currentId)
						process.Kill();
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Error killing process {process.ProcessName}: {ex.Message}");
				}
			}
		}
	}
}
