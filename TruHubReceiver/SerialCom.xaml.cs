using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using WebSocketSharp;
using WebSocketSharp.Server;
using static WebRTCSignalingClient;
using TruecastPOCClient;
using TruecastSender;
using System.ComponentModel;


namespace TruHubReceiver
{
	/// <summary>
	/// Interaction logic for SerialCom.xaml
	/// </summary>
	public partial class SerialCom : Window
	{
		private WebSocket ws;
		private string tag = "TAGR";
		private const int maxRetries = 20;
		public SerialCom()
		{
			InitializeComponent();
			
			MainFrame.Navigate(new MenuItem("SerialCom"));
		}
		private async void BtnConnect_Click(object sender, RoutedEventArgs e)
		{
			string ipConnect = txtSigIP.Text;
			if (!string.IsNullOrEmpty(ipConnect))
			{
				ConfigManager configManager = new ConfigManager();
				tag = configManager.GetTag();

				PresetConfigManager.InitPreset();
				if (ipConnect.ToLower() == "localhost")
				{
					ws = new WebSocket(string.Format("ws://{0}:8080/signaling", ipConnect.ToLower()));
				}
				else
				{
					ws = new WebSocket(string.Format("ws://{0}:8000/signaling", ipConnect.ToLower()));
				}

				ws.OnMessage += (sender, e) => HandleSignalingMessage(e, e.Data);
				ws.OnError += (sender, e) => OnWebSocketError(e.Message);

				// Start connection attempt asynchronously
				await ConnectWebSocketAsync();
			}
			else
			{
				MessageBox.Show("Please enter value for singnaling server");
			}

			
		}
		private void OnWebSocketError(string errorMessage)
		{
			// This will be triggered when there is an error in the WebSocket connection
			Dispatcher.Invoke(() =>
			{
				StatusLabel.Content = $"Error: {errorMessage}";
				StatusLabel.Foreground = Brushes.Red;
				StatusLabel.Visibility = Visibility.Visible;
			});
		}

		private async Task ConnectWebSocketAsync()
		{
			try
			{
				// Start the connection process
				ws.Connect();
				// Retry the connection until state is Open or max retries are exceeded
				int retryCount = 0;
				while (ws.ReadyState != WebSocketState.Open && retryCount < maxRetries)
				{
					retryCount++;
					ws.Close();
					ws.Connect();
					// Update UI to show "Connecting..."
					Dispatcher.Invoke(() =>
					{
						StatusLabel.Content = "Connecting...";
						StatusLabel.Foreground = Brushes.GreenYellow;
						StatusLabel.Visibility = Visibility.Visible;
					});

					//await Task.Delay(5); // Wait 500ms before retrying

					// If WebSocket is still not open, try to ping to ensure the connection is checked

				}

				// Check if WebSocket is connected
				if (ws.ReadyState == WebSocketState.Open)
				{
					OnWebSocketOpen();


				}
				else
				{
					ShowConnectionFailedMessage();
				}
			}
			catch (Exception ex)
			{
				// Handle connection failure
				ShowConnectionFailedMessage();
				Console.WriteLine($"WebSocket connection error: {ex.Message}");
			}

		}

		private void HandleSignalingMessage(MessageEventArgs e, string message)
		{
			// Handle WebSocket signaling messages

			if (message.StartsWith("SND"))
			{
				var data = message.Split(",");
				if (data[1] == "SRL")
				{
					foreach (PresetConfig preset in PresetConfigManager.presetConfigs)
					{
						if (preset.Preset == data[2])
						{
							excutePreset(preset);
						}
					}
				}
			}






		}
		private void excutePreset(PresetConfig preset)
		{



			SerialComm serialComm = new SerialComm();
			serialComm.LogCallback = (message) =>
			{
				Dispatcher.Invoke(() => UpdateLog(message));
			};
           
            serialComm.Init();
            //serialComm.OpenPort();

            if (serialComm.IsOpen)
			{
				UpdateLog("Port Open");
				serialComm.WriteData(preset.TriggerOn);
				UpdateLog(preset.TriggerOn);
				Thread.Sleep(preset.duration);
				serialComm.WriteData(preset.TriggerOFF);
				UpdateLog(preset.TriggerOFF);
			}
			else
			{
				UpdateLog(String.Format("{0} Recieved. Fail to Open Com port {1}", preset.Preset, preset.ComPort));
//				MessageBox.Show(String.Format("{0} Recieved. Fail to Open Com port {1}", preset.Preset, preset.ComPort));

			}
		}


		private void UpdateLog(string logData)
		{
			LogHelper.LogInfo(logData);
			Dispatcher.Invoke(() =>
			{
				lstLogs.Items.Add(logData);
			});
		}
		private void ShowConnectionFailedMessage()
		{
			// Display failure message if connection fails
			Dispatcher.Invoke(() =>
			{
				StatusLabel.Content = "Unable to connect. Please try again...";
				StatusLabel.Foreground = Brushes.Red;
				StatusLabel.Visibility = Visibility.Visible;
			});
			Console.WriteLine("WebSocket failed to open within the timeout period.");
		}
		private void OnWebSocketOpen()
		{
			// This will be triggered when the WebSocket connection is successfully opened
			//StartAnimations();
			//ws.Send("Request,TAGR,49.36.213.24,5004");
			ws.Send("Request,TAGR," + SDPHelper.GetLocalIPAddress() + ",5004");
			ws.Send("RCV,REG,TAGR");
		}
        protected override void OnClosing(CancelEventArgs e)
        {
            if (ws != null)
            {
                if (ws.ReadyState == WebSocketState.Open)
                {
                    ws.Send("Disconnect, CLT," + SDPHelper.GetLocalIPAddress());
                    //ws.Send("Request,TAGR,49.36.213.24,5004");
                }
                ws.Close();
                ws = null;
            }
			
            base.OnClosing(e);
        }
    }
}
