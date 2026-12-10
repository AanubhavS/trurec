using System.Timers;
using TruHubReceiver.Business;
using TruHubReceiver.Model;

namespace TruHubReceiver.Services
{
	public interface IChannelScheduleListener
	{
		void OnChannelChanged(ChannelApiResponse channel);

		void OnNoChannel();
	}

	/// <summary>
	/// Har minute server se scheduled channel laata hai (pehle ye App.xaml.cs mein tha)
	/// aur active Live screen ko batata hai.
	/// </summary>
	public sealed class ScheduleService
	{
		private readonly ConnectService _connectService;
		private readonly UserSession _session;
		private readonly IUiDispatcher _ui;

		private System.Timers.Timer? _initialTimer;
		private System.Timers.Timer? _repeatingTimer;
		private IChannelScheduleListener? _listener;
		private ChannelApiResponse? _previousChannel;
		private int _userId;
		private bool _running;

		public ScheduleService(ConnectService connectService, UserSession session, IUiDispatcher ui)
		{
			_connectService = connectService;
			_session = session;
			_ui = ui;
		}

		/// <summary>
		/// Polling shuru karta hai aur <paramref name="listener"/> ko active screen banata hai.
		/// Pichli screen ka audio band ho jaata hai, nayi screen ko turant fresh data milta hai.
		/// </summary>
		public async void Start(int userId, IChannelScheduleListener listener)
		{
			var previousListener = _listener;
			_listener = listener;
			_userId = userId;
			_previousChannel = null;
			_running = true;

			if (previousListener != null && !ReferenceEquals(previousListener, listener))
				previousListener.OnNoChannel();

			await SafeRefreshAsync();

			if (_running && _initialTimer == null && _repeatingTimer == null)
				StartTimers();
		}

		public void Detach(IChannelScheduleListener listener)
		{
			if (ReferenceEquals(_listener, listener))
				_listener = null;
		}

		public void Stop()
		{
			_running = false;
			_listener = null;
			_previousChannel = null;

			_initialTimer?.Dispose();
			_initialTimer = null;
			_repeatingTimer?.Stop();
			_repeatingTimer?.Dispose();
			_repeatingTimer = null;
		}

		private void StartTimers()
		{
			// Pehli call agle poore minute par, phir har 60 second.
			DateTime now = DateTime.Now;
			DateTime nextFullMinute = now.AddMinutes(1).AddSeconds(-now.Second).AddMilliseconds(-now.Millisecond);
			double firstInterval = (nextFullMinute - now).TotalMilliseconds;

			_initialTimer = new System.Timers.Timer(firstInterval) { AutoReset = false };
			_initialTimer.Elapsed += (sender, e) =>
			{
				_initialTimer?.Dispose();
				_initialTimer = null;
				OnTimerElapsed(sender, e);
				if (_running)
				{
					_repeatingTimer = new System.Timers.Timer(60000) { AutoReset = true };
					_repeatingTimer.Elapsed += OnTimerElapsed;
					_repeatingTimer.Enabled = true;
				}
			};
			_initialTimer.Enabled = true;
		}

		private async void OnTimerElapsed(object? sender, ElapsedEventArgs e) => await SafeRefreshAsync();

		private async Task SafeRefreshAsync()
		{
			try
			{
				await RefreshAsync();
			}
			catch (Exception ex)
			{
				LogHelper.LogError($"Schedule fetch failed: {ex.Message}");
			}
		}

		private async Task RefreshAsync()
		{
			object? response = await _connectService.GetScheduleData(_userId, _session.Token ?? string.Empty);
			var channel = response as ChannelApiResponse;

			if (channel?.Details != null)
			{
				if (_previousChannel?.Details == null || _previousChannel.Details.ID != channel.Details.ID)
				{
					_previousChannel = channel;
					_ui.Invoke(() => _listener?.OnChannelChanged(channel));
				}
			}
			else
			{
				_previousChannel = null;
				_ui.Invoke(() => _listener?.OnNoChannel());
			}
		}
	}
}
