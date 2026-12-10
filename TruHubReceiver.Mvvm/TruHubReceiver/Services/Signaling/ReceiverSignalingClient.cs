using TruHubReceiver.Services.Streaming;
using WebSocketSharp;

namespace TruHubReceiver.Services.Signaling
{
	/// <summary>
	/// Serial Communication screen ka WebSocket signaling connection (pehle SerialCom.xaml.cs mein tha).
	/// </summary>
	public sealed class ReceiverSignalingClient
	{
		private const int MaxRetries = 20;
		private readonly WebSocket _ws;

		public event Action<string>? MessageReceived;
		public event Action<string>? Error;

		public ReceiverSignalingClient(string host)
		{
			string h = host.ToLower();
			int port = h == "localhost" ? 8080 : 8000;
			_ws = new WebSocket($"ws://{h}:{port}/signaling");
			_ws.OnMessage += (sender, e) => MessageReceived?.Invoke(e.Data);
			_ws.OnError += (sender, e) => Error?.Invoke(e.Message);
		}

		/// <summary>Connect karta hai, open na ho to <see cref="MaxRetries"/> baar retry. Open hua to true.</summary>
		public bool Connect(Action? onRetry = null)
		{
			_ws.Connect();
			int retryCount = 0;
			while (_ws.ReadyState != WebSocketState.Open && retryCount < MaxRetries)
			{
				retryCount++;
				_ws.Close();
				_ws.Connect();
				onRetry?.Invoke();
			}

			return _ws.ReadyState == WebSocketState.Open;
		}

		public void Register()
		{
			_ws.Send("Request,TAGR," + WebRTCSignalingClient.SDPHelper.GetLocalIPAddress() + ",5004");
			_ws.Send("RCV,REG,TAGR");
		}

		public void Disconnect()
		{
			if (_ws.ReadyState == WebSocketState.Open)
				_ws.Send("Disconnect, CLT," + WebRTCSignalingClient.SDPHelper.GetLocalIPAddress());

			_ws.Close();
		}
	}
}
