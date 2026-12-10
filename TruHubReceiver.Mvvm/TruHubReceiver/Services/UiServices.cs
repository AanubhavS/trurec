using System.Windows;
using System.Windows.Threading;
using TruHubReceiver.Common;

namespace TruHubReceiver.Services
{
	public interface IDialogService
	{
		void ShowMessage(string message, string? caption = null);
	}

	public sealed class DialogService : IDialogService
	{
		public void ShowMessage(string message, string? caption = null)
		{
			if (caption is null)
				MessageBox.Show(message);
			else
				MessageBox.Show(message, caption);
		}
	}

	public interface INetworkService
	{
		bool IsInternetAvailable();
	}

	public sealed class NetworkService : INetworkService
	{
		public bool IsInternetAvailable() => NetWorkConnectivityStatus.IsInternetAvailable();
	}

	/// <summary>Background thread se UI thread par kaam bhejne ke liye.</summary>
	public interface IUiDispatcher
	{
		void Invoke(Action action);
	}

	public sealed class WpfUiDispatcher : IUiDispatcher
	{
		private readonly Dispatcher _dispatcher;

		public WpfUiDispatcher(Dispatcher dispatcher) => _dispatcher = dispatcher;

		public void Invoke(Action action)
		{
			if (_dispatcher.CheckAccess())
				action();
			else
				_dispatcher.Invoke(action);
		}
	}
}
