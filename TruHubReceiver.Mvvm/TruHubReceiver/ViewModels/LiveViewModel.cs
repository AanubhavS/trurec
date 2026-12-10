using TruHubReceiver.Model;
using TruHubReceiver.Mvvm;
using TruHubReceiver.Services;

namespace TruHubReceiver.ViewModels
{
	/// <summary>Live Feed screen: scheduled channel ka naam dikhata hai aur uska audio chalata hai.</summary>
	public sealed class LiveViewModel : ViewModelBase, IHeaderHost, IChannelScheduleListener
	{
		private const string NoAudioText = "No audio available.";

		private readonly ScheduleService _scheduleService;
		private readonly IAudioPlayer _audio;

		private string _statusText = string.Empty;
		private string _statusColor = "GreenYellow";
		private string _scriptText = string.Empty;
		private bool _isLive;

		public LiveViewModel(ScheduleService scheduleService, IAudioPlayer audio, UserSession session, HeaderViewModel header)
		{
			_scheduleService = scheduleService;
			_audio = audio;
			Header = header;

			_scheduleService.Start(session.Id, this);
		}

		public HeaderViewModel Header { get; }

		public string StatusText
		{
			get => _statusText;
			private set => SetProperty(ref _statusText, value);
		}

		/// <summary>Status label ka rang (WPF color naam, jaise "SkyBlue").</summary>
		public string StatusColor
		{
			get => _statusColor;
			private set => SetProperty(ref _statusColor, value);
		}

		public string ScriptText
		{
			get => _scriptText;
			private set => SetProperty(ref _scriptText, value);
		}

		/// <summary>True hone par Live button aur status label blink karte hain.</summary>
		public bool IsLive
		{
			get => _isLive;
			private set => SetProperty(ref _isLive, value);
		}

		public void OnChannelChanged(ChannelApiResponse channel)
		{
			IsLive = true;
			StatusText = channel.Details?.ChannelName ?? string.Empty;
			StatusColor = "SkyBlue";

			string? link = channel.Details?.Link;
			if (!string.IsNullOrEmpty(link))
			{
				PlayAudio(link);
			}
			else
			{
				_audio.Stop();
				IsLive = false;
				ScriptText = NoAudioText;
			}
		}

		public void OnNoChannel()
		{
			IsLive = false;
			_audio.Stop();
			StatusText = "No channel scheduled right now.";
			StatusColor = "Wheat";
		}

		public void Cleanup()
		{
			_audio.Stop();
			_scheduleService.Detach(this);
		}

		private void PlayAudio(string url)
		{
			try
			{
				_audio.Stop();

				if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
				{
					IsLive = false;
					ScriptText = NoAudioText;
				}

				_audio.Play(url);
			}
			catch (Exception)
			{
				IsLive = false;
				ScriptText = NoAudioText;
			}
		}
	}
}
