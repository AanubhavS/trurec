using System.Windows.Input;
using TruHubReceiver.Mvvm;
using TruHubReceiver.Services;

namespace TruHubReceiver.ViewModels
{
	/// <summary>Jis screen par upar wala header (menu) hota hai.</summary>
	public interface IHeaderHost
	{
		HeaderViewModel Header { get; }
	}

	/// <summary>Top menu bar: Live, Serial Communication, user name, Logout. (Pehle MenuItem page.)</summary>
	public sealed class HeaderViewModel : ViewModelBase
	{
		private readonly UserSession _session;
		private readonly INetworkService _network;
		private readonly IDialogService _dialog;
		private readonly INavigationService _navigation;

		public HeaderViewModel(UserSession session, INetworkService network, IDialogService dialog, INavigationService navigation)
		{
			_session = session;
			_network = network;
			_dialog = dialog;
			_navigation = navigation;

			UserName = session.UserName;
			ShowLiveCommand = new RelayCommand(_ => _navigation.ShowLive(this));
			ShowSerialComCommand = new RelayCommand(_ => _navigation.ShowSerialCom(this));
			LogoutCommand = new RelayCommand(_ => Logout());
		}

		public string? UserName { get; }

		public ICommand ShowLiveCommand { get; }

		public ICommand ShowSerialComCommand { get; }

		public ICommand LogoutCommand { get; }

		private void Logout()
		{
			if (_network.IsInternetAvailable())
			{
				_session.Reset();
				_navigation.LogoutAndRestart();
			}
			else
			{
				_dialog.ShowMessage("No Active Internet Connection", "Warning");
			}
		}
	}
}
