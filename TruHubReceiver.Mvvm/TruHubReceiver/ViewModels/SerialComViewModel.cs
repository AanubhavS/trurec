using System.Collections.ObjectModel;
using System.Windows.Input;
using TruHubReceiver.Mvvm;
using TruHubReceiver.Services;
using TruHubReceiver.Services.Serial;
using TruHubReceiver.Services.Signaling;

namespace TruHubReceiver.ViewModels
{
	/// <summary>
	/// Serial Communication screen: signaling server se judta hai aur "SND,SRL,&lt;preset&gt;"
	/// message aane par us preset ko serial port par chalata hai.
	/// </summary>
	public sealed class SerialComViewModel : ViewModelBase, IHeaderHost
	{
		private readonly IDialogService _dialog;
		private readonly IUiDispatcher _ui;
		private readonly PresetTriggerService _presetTrigger;

		private ReceiverSignalingClient? _signaling;
		private string _signalingHost = "localhost";
		private string _statusText = string.Empty;
		private string _statusColor = "GreenYellow";

		public SerialComViewModel(IDialogService dialog, IUiDispatcher ui, PresetTriggerService presetTrigger, HeaderViewModel header)
		{
			_dialog = dialog;
			_ui = ui;
			_presetTrigger = presetTrigger;
			Header = header;

			ConnectCommand = new RelayCommand(_ => Connect());
		}

		public HeaderViewModel Header { get; }

		public ObservableCollection<string> Logs { get; } = new();

		public string SignalingHost
		{
			get => _signalingHost;
			set => SetProperty(ref _signalingHost, value);
		}

		public string StatusText
		{
			get => _statusText;
			private set => SetProperty(ref _statusText, value);
		}

		public string StatusColor
		{
			get => _statusColor;
			private set => SetProperty(ref _statusColor, value);
		}

		public ICommand ConnectCommand { get; }

		public void OnClosing()
		{
			_signaling?.Disconnect();
			_signaling = null;
		}

		private void Connect()
		{
			string host = SignalingHost;
			if (string.IsNullOrEmpty(host))
			{
				_dialog.ShowMessage("Please enter value for singnaling server");
				return;
			}

			PresetConfigManager.InitPreset();

			_signaling = new ReceiverSignalingClient(host);
			_signaling.MessageReceived += OnSignalingMessage;
			_signaling.Error += message => _ui.Invoke(() => SetStatus($"Error: {message}", "Red"));

			try
			{
				bool connected = _signaling.Connect(onRetry: () => _ui.Invoke(() => SetStatus("Connecting...", "GreenYellow")));
				if (connected)
					_signaling.Register();
				else
					ShowConnectionFailed();
			}
			catch (Exception ex)
			{
				ShowConnectionFailed();
				Console.WriteLine($"WebSocket connection error: {ex.Message}");
			}
		}

		// WebSocket thread par chalta hai.
		private void OnSignalingMessage(string message)
		{
			if (!message.StartsWith("SND"))
				return;

			var data = message.Split(",");
			if (data[1] == "SRL")
			{
				foreach (PresetConfig preset in PresetConfigManager.presetConfigs)
				{
					if (preset.Preset == data[2])
						_presetTrigger.Execute(preset, AddLog);
				}
			}
		}

		private void AddLog(string logData)
		{
			LogHelper.LogInfo(logData);
			_ui.Invoke(() => Logs.Add(logData));
		}

		private void ShowConnectionFailed()
		{
			_ui.Invoke(() => SetStatus("Unable to connect. Please try again...", "Red"));
			Console.WriteLine("WebSocket failed to open within the timeout period.");
		}

		private void SetStatus(string text, string color)
		{
			StatusText = text;
			StatusColor = color;
		}
	}
}
