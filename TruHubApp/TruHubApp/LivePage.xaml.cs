using NAudio.Wave;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using TruecastPOCClient;
using TruecastReciever;
using TruecastSender;
using WebSocketSharp;
using WebSocketSharp.Server;

using static WebRTCSignalingClient;

namespace TruHubApp
{
	public partial class LivePage : Window
	{
		private WebSocket ws;
		private int retryCount = 0;
		private const int maxRetries = 20;
		private string tag = "TAGR";
		private CancellationTokenSource cts;
		RTPClient rTPClient = null;
		private RTPServer rTPServer;
		private bool isStreamingStarted = false;
		private BufferedWaveProvider waveProvider;
		private WaveOutEvent waveOut;
		private WaveInEvent waveIn;
		public LivePage()
		{
			InitializeComponent();
			MainFrame.Navigate(new test("LivePage"));
			rTPServer = new RTPServer();
			//SDPHelper.getAll();
			// InitializeWebSocket();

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

				// Event Handlers for WebSocket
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
		private string GetPublicIPAddress()
		{
			using (var webClient = new System.Net.WebClient())
			{
				return webClient.DownloadString("https://api.ipify.org").Trim();
			}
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
					if (isStreamingStarted == false)
					{
						StartStreaming();
						StartListening();
						isStreamingStarted = true;
					}//if (rTPClient == null)
					//{
					//	rTPClient = new RTPClient();
					//}

					//rTPClient.Start(ws);
					//               if (ws != null && !isStreamingStarted)
					//               {

					//	rTPServer.RegisterClient("127.0.0.1", 5000);
					//                   rTPServer.StartStreaming();
					//                   isStreamingStarted = true;
					//               }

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

		private void OnWebSocketOpen()
		{
			// This will be triggered when the WebSocket connection is successfully opened
			StartAnimations();
			//ws.Send("Request,TAGR,49.36.213.24,5004");
			ws.Send("Request,TAGR," + SDPHelper.GetLocalIPAddress() + ",5004");
			ws.Send("RCV,REG,TAGR");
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


		private void StartAnimations()
		{
			// Start animations after successful connection
			Dispatcher.Invoke(() =>
			{
				var liveButtonAnimation = (Storyboard)FindResource("LiveButtonAnimation");
				liveButtonAnimation.Begin();

				StatusLabel.Content = "Live...";
				StatusLabel.Foreground = Brushes.SkyBlue;
				StatusLabel.Visibility = Visibility.Visible;

				var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
				scriptTextPulse.Begin();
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

		private void HandleSignalingMessage(MessageEventArgs e, string message)
		{
			// Handle WebSocket signaling messages


			if (e.IsBinary)
			{
				if (waveProvider != null)
					ProcessIncomingRTPPacket(e.RawData);
			}
			else if (message.StartsWith("Hi"))
			{
				ws.Send("Request,TAGR," + SDPHelper.GetLocalIPAddress() + ",5004");
				UpdateLog("Message received: " + message);  //ws.Send("Request,TAGR,49.36.213.24,5004");
			}
			else if (message.StartsWith("SND"))
			{
				UpdateLog("Message received: " + message);
				var data = message.Split(",");
				if (data[1] == "SRL")
				{
					foreach (PresetConfig preset in PresetConfigManager.presetConfigs)
					{
						if (preset.Preset == data[2])
						{
							ExecutePreset(preset);
						}
					}
				}
				else if (data[1] == "REG")
				{
					StartAnimations();
					if (!isStreamingStarted)
					{
						StartStreaming();
						StartListening();
						isStreamingStarted = true;
					}
				}
			}
			else if (message.StartsWith("Request"))
			{
				UpdateLog("Message received: " + message);
				var splitstr = message.Split(',');
				if (splitstr[1] == "TAGS")
				{
					rTPServer.RegisterClient(splitstr[2], int.Parse(splitstr[3]));
					if (!isStreamingStarted)
					{
						StartStreaming();
						StartListening();
						isStreamingStarted = true;
					}
				}
			}
			else if (message.StartsWith("HandShake"))
			{
				UpdateLog("Message received: " + message);
				var splitstr = message.Split(',');
				if (splitstr[1] == "TAGS")
				{
					rTPServer.RegisterClient(splitstr[2], int.Parse(splitstr[3]));
					if (!isStreamingStarted)
					{
						StartStreaming();
						StartListening();
						isStreamingStarted = true;
					}
				}
			}
			else if (message.StartsWith("TAGN"))
			{
				UpdateLog("Message received: " + message);
				Dispatcher.Invoke(() =>
				{
					StatusLabel.Content = "No Sender Found";
					StatusLabel.Foreground = Brushes.White;
					StatusLabel.Visibility = Visibility.Visible;
				});


			}

			else if (message.StartsWith("Disconnect"))
			{
				UpdateLog("Message received: " + message);
				rTPServer.DisconnectSingle();
				Dispatcher.Invoke(() =>
				{
					StatusLabel.Content = "No Sender Found";
					StatusLabel.Foreground = Brushes.White;
					StatusLabel.Visibility = Visibility.Visible;
				});
				
				StopStreaming();
				StopListening();
				isStreamingStarted = false;
				//ws?.Close();
				//ws = null;
			}
			else if (message.StartsWith("SERVER_SHUTDOWN"))
			{
				StopStreaming();
				StopListening();
				isStreamingStarted = false;
				ws?.Close();
				ws = null;
				UpdateLog("Server Shutdown try reconnect after some time");
				Dispatcher.Invoke(() =>
				{
					StatusLabel.Content = "No Sender Found";
					StatusLabel.Foreground = Brushes.White;
					StatusLabel.Visibility = Visibility.Visible;
				});
			}
			else if (message.StartsWith("Send"))
			{
				UpdateLog("Message received: " + message);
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
		private void ExecutePreset(PresetConfig preset)
		{
			SerialComm serialComm = new SerialComm();
			serialComm.Init();
			serialComm.OpenPort();

			if (serialComm.IsOpen)
			{
				serialComm.WriteData(preset.TriggerOn);
				Thread.Sleep(preset.duration); // Still blocking but minimal
				serialComm.WriteData(preset.TriggerOFF);
			}
			else
			{
				MessageBox.Show($"{preset.Preset} received. Failed to open COM port {preset.ComPort}.");
			}
		}

		protected override void OnClosing(CancelEventArgs e)
		{
			cts?.Cancel();
			StopStreaming();
			StopListening();
			isStreamingStarted = false;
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

		private void StartStreaming()
		{
			// Set up audio capture (microphone input)
			waveIn = new WaveInEvent
			{
				WaveFormat = new WaveFormat(8000, 16, 1) // 8kHz, 16-bit, mono
			};

			waveIn.DataAvailable += (sender, e) =>
			{
				try
				{
					// Create an RTP packet with audio data
					byte[] rtpPacket = new byte[12 + e.Buffer.Length];
					rtpPacket[0] = 0x80; // RTP Version 2
					rtpPacket[1] = 0x00; // Payload type (dynamic)
					Buffer.BlockCopy(e.Buffer, 0, rtpPacket, 12, e.Buffer.Length);

					// Send the RTP packet over WebSocket
					ws.Send(rtpPacket);
					//ws.Send("rcver sent");
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Error sending audio: {ex.Message}");
				}
			};

			waveIn.StartRecording();
			Console.WriteLine("Audio streaming started...");
		}

		private void StartListening()
		{
			if (waveOut != null)
			{
				waveOut.Stop();
				waveOut.Dispose();
				waveOut = null;
			}

			if (waveProvider != null)
			{
				waveProvider = null; // Clear any previous buffer
			}
			// Set up audio playback
			waveProvider = new BufferedWaveProvider(new WaveFormat(8000, 16, 1))
			{
				BufferDuration = TimeSpan.FromSeconds(1),
				DiscardOnBufferOverflow = true
			};

			waveOut = new WaveOutEvent();
			waveOut.Init(waveProvider);
			waveOut.Play();

			Console.WriteLine("Listening for audio...");
		}

		private void ProcessIncomingRTPPacket(byte[] rtpPacket)
		{
			try
			{
				// RTP header is 12 bytes, extract the payload
				byte[] audioData = new byte[rtpPacket.Length - 12];
				Buffer.BlockCopy(rtpPacket, 12, audioData, 0, audioData.Length);

				// Add the audio payload to the playback buffer
				waveProvider.AddSamples(audioData, 0, audioData.Length);
				ws.Send("Receiver Data");
				//Console.WriteLine($"Received RTP packet with audio data: {audioData.Length} bytes");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error processing RTP packet: {ex.Message}");
			}
		}
		private void ClearLog()
		{
			//LogHelper.LogInfo(logData);
			Dispatcher.Invoke(() =>
			{
				if (lstLogs.Items.Count > 0)
				{
					lstLogs.Items.Clear();
				}
			});
		}
		public void StopStreaming()
		{
			// This will stop the recording and streaming when WebSocket is closed or manually called
			if (waveIn != null)
			{
				waveIn.StopRecording();
				waveIn.Dispose();
				Console.WriteLine("Stopped audio capture.");
			}

			if (waveOut != null)
			{
				waveOut.Stop();
				waveOut.Dispose();
				Console.WriteLine("Stopped audio playback.");
			}

			//ws?.Close();
			//ws = null;

			Console.WriteLine("Disconnected from server.");
		}

		public void Disconnect()
		{
			StopStreaming(); // Calling StopStreaming here also ensures stopping the audio capture
		}
		public void StopListening()
		{
			// Stop the playback and clean up the waveOut and waveProvider
			if (waveOut != null)
			{
				waveOut.Stop();
				waveOut.Dispose();
				waveOut = null;
				Console.WriteLine("Stopped audio playback.");
			}

			if (waveProvider != null)
			{
				waveProvider = null; // Release the provider
				Console.WriteLine("Cleared audio buffer.");
			}

			Console.WriteLine("Stopped listening.");
		}
	}

}
