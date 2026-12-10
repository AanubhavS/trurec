using System.Windows;
using TruHubReceiver.Business;
using TruHubReceiver.Services.Serial;
using TruHubReceiver.ViewModels;
using TruHubReceiver.Views;

namespace TruHubReceiver.Services
{
	public interface INavigationService
	{
		void ShowLogin();

		/// <param name="source">Jis ViewModel se navigate kiya; uski window hide hogi.</param>
		void ShowLive(object source);

		void ShowSerialCom(object source);

		void ShowTriggerConfig(int presetId = 1);

		void LogoutAndRestart();
	}

	/// <summary>
	/// Windows banata hai, unhe ViewModel deta hai, aur screens ke beech switch karta hai.
	/// Ye app ka composition root bhi hai (plain DI, koi container nahi).
	/// </summary>
	public sealed class NavigationService : INavigationService
	{
		private readonly IDialogService _dialog;
		private readonly INetworkService _network;
		private readonly IUiDispatcher _ui;
		private readonly ConnectService _connectService;
		private readonly UserSession _session;
		private readonly ScheduleService _scheduleService;

		public NavigationService(
			IDialogService dialog,
			INetworkService network,
			IUiDispatcher ui,
			ConnectService connectService,
			UserSession session,
			ScheduleService scheduleService)
		{
			_dialog = dialog;
			_network = network;
			_ui = ui;
			_connectService = connectService;
			_session = session;
			_scheduleService = scheduleService;
		}

		public void ShowLogin()
		{
			var window = CreateLoginWindow();
			Application.Current.MainWindow = window;
			window.Show();
		}

		public void ShowLive(object source)
		{
			var vm = new LiveViewModel(_scheduleService, new AudioPlayerService(), _session, CreateHeader());
			var window = new LiveWindow { DataContext = vm };
			window.Closed += (_, _) => vm.Cleanup();

			Application.Current.MainWindow = window;
			window.Show();
			HideWindowOf(source);
		}

		public void ShowSerialCom(object source)
		{
			var vm = new SerialComViewModel(_dialog, _ui, new PresetTriggerService(), CreateHeader());
			var window = new SerialComWindow { DataContext = vm };
			window.Closing += (_, _) => vm.OnClosing();

			window.Show();
			Application.Current.MainWindow = window;
			HideWindowOf(source);
		}

		public void ShowTriggerConfig(int presetId = 1)
		{
			var window = new TriggerConfigWindow { DataContext = new TriggerConfigViewModel(presetId) };
			window.Show();
		}

		public void LogoutAndRestart()
		{
			_scheduleService.Stop();

			// Nayi Login window pehle MainWindow banti hai, taaki baaki windows band hone par app band na ho.
			var login = CreateLoginWindow();
			Application.Current.MainWindow = login;
			login.Show();

			foreach (var window in Application.Current.Windows.Cast<Window>().ToList())
			{
				if (!ReferenceEquals(window, login))
					window.Close();
			}
		}

		private LoginWindow CreateLoginWindow()
		{
			var vm = new LoginViewModel(_connectService, _network, _dialog, _session, this);
			return new LoginWindow { DataContext = vm };
		}

		private HeaderViewModel CreateHeader() => new HeaderViewModel(_session, _network, _dialog, this);

		private static void HideWindowOf(object source)
		{
			foreach (Window window in Application.Current.Windows)
			{
				var context = window.DataContext;
				bool owns = ReferenceEquals(context, source)
					|| (context is IHeaderHost host && ReferenceEquals(host.Header, source));

				if (owns && !ReferenceEquals(window, Application.Current.MainWindow))
					window.Hide();
			}
		}
	}
}
