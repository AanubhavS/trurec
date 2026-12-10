using System.Windows.Input;
using TruHubReceiver.Business;
using TruHubReceiver.Model;
using TruHubReceiver.Mvvm;
using TruHubReceiver.Services;

namespace TruHubReceiver.ViewModels
{
	public sealed class LoginViewModel : ViewModelBase
	{
		private readonly ConnectService _connectService;
		private readonly INetworkService _network;
		private readonly IDialogService _dialog;
		private readonly UserSession _session;
		private readonly INavigationService _navigation;

		private string _email = string.Empty;
		private string _password = string.Empty;
		private bool _isPasswordVisible;
		private bool _isBusy;

		public LoginViewModel(
			ConnectService connectService,
			INetworkService network,
			IDialogService dialog,
			UserSession session,
			INavigationService navigation)
		{
			_connectService = connectService;
			_network = network;
			_dialog = dialog;
			_session = session;
			_navigation = navigation;

			LoginCommand = new AsyncRelayCommand(LoginAsync, () => !IsBusy);
			TogglePasswordVisibilityCommand = new RelayCommand(_ => IsPasswordVisible = !IsPasswordVisible);
		}

		public string Email
		{
			get => _email;
			set => SetProperty(ref _email, value);
		}

		public string Password
		{
			get => _password;
			set => SetProperty(ref _password, value);
		}

		public bool IsPasswordVisible
		{
			get => _isPasswordVisible;
			set => SetProperty(ref _isPasswordVisible, value);
		}

		/// <summary>True ho to loader dikhta hai aur Login button disable rehta hai.</summary>
		public bool IsBusy
		{
			get => _isBusy;
			private set
			{
				if (SetProperty(ref _isBusy, value))
					CommandManager.InvalidateRequerySuggested();
			}
		}

		public ICommand LoginCommand { get; }

		public ICommand TogglePasswordVisibilityCommand { get; }

		private async Task LoginAsync()
		{
			if (!await Task.Run(_network.IsInternetAvailable))
			{
				_dialog.ShowMessage("No Active Internet Connection", "Warning");
				return;
			}

			IsBusy = true;
			var loginModel = new LoginModel { Email = Email, Password = Password };

			string alertMsg = string.Empty;
			if (string.IsNullOrEmpty(loginModel.Email))
			{
				alertMsg = "User name is required";
			}
			else if (string.IsNullOrEmpty(loginModel.Password))
			{
				alertMsg = "Password is required";
			}
			else if (loginModel.Email.Length > 250 || loginModel.Password.Length > 50)
			{
				alertMsg = "Invalid login credentials";
				Email = string.Empty;
				Password = string.Empty;
			}

			if (!string.IsNullOrEmpty(alertMsg))
			{
				IsBusy = false;
				_dialog.ShowMessage(alertMsg, "Warning");
				return;
			}

			ApiResponse? response;
			try
			{
				response = await _connectService.UserLoginAsync(loginModel);
			}
			finally
			{
				IsBusy = false;
			}

			if (response == null)
				return;

			if (response.StatusCode == 200)
			{
				_session.UserName = response.Details.Name;
				_session.Token = response.Token;
				_session.Password = loginModel.Password;
				_session.Id = response.Details.Id;
				_session.UserEmail = response.Details.UserEmail;

				_navigation.ShowLive(this);
			}
			else
			{
				_dialog.ShowMessage(response.Message, "Warning");
			}
		}
	}
}
