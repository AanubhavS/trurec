using System;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using Microsoft.MixedReality.WebRTC;
using NAudio.Wave;
using TruecastPOCClient;
using TruecastSender;
using WebSocketSharp;
using static WebRTCSignalingClient;

namespace TruHubSenderApp
{
    public partial class MainWindow : Window
    {
        private WebSocket ws;
        private WebRTCSignalingClient signaling;
        private RTPServer rTPServer;
        private Thread childThread;
        private bool isRun = true;
        private bool isStreamingStarted = false;
        private bool ConnectedClicked = false;
        private string fqdn = "localhost";
        private string tag = "TAGR";
        RTPClient rTPClient = null;
        private BufferedWaveProvider waveProvider;
        private WaveOutEvent waveOut;
        private WaveInEvent waveIn;

        public MainWindow()
        {
            InitializeComponent();
            rTPServer = new RTPServer();
            LogHelper.InitLogging();
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (ws != null && ws.ReadyState == WebSocketState.Open)
            {
                if (!isStreamingStarted && !ConnectedClicked)
                {
                    StartStreaming();
                    StartListening();
                    isStreamingStarted = true;
                    ConnectedClicked = true;
                }
                //if (rTPClient == null)
                //{
                //	rTPClient = new RTPClient();
                //}

                //rTPClient.Start(ws);
                //if (ws != null && !isStreamingStarted)
                //{
                //	UpdateLog("Started stream");
                //	rTPServer.RegisterClient("127.0.0.1", 5000);
                //	rTPServer.StartStreaming();
                //	isStreamingStarted = true;
                //} 
            }
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ipConnect = txtSigIP.Text;
                if (!string.IsNullOrEmpty(ipConnect))
                {
                    if (ipConnect.ToLower() == "localhost")
                    {
                        ws = new WebSocket(string.Format("ws://{0}:8080/signaling", ipConnect.ToLower()));
                    }
                    else
                    {
                        ws = new WebSocket(string.Format("ws://{0}:8000/signaling", ipConnect.ToLower()));
                    }
                    ws.OnMessage += (s, ev) => HandleSignalingMessage(ev, ev.Data);
                    ws.OnError += (s, ev) => LogHelper.LogError("WebSocket error: " + ev.Message);
                    ws.OnOpen += (s, ev) => LogHelper.LogDebug("WebSocket connection opened.");
                    ws.Connect();

                    if (ws.ReadyState == WebSocketState.Open)
                    {
                        isRun = true;
                        childThread = new Thread(CallToChildThread);
                        childThread.Start();

                        ws.Send(SenderMessage.RegisterMessage(tag,SDPHelper.GetLocalIPAddress()));
                        UpdateLog("Connected to signaling server");
                    }
                    else
                    {
                        throw new Exception("WebSocket connection failed.");
                    }
                }
                else
                {
                    MessageBox.Show("Please enter value for singnaling server");
                }

            }
            catch (Exception ex)
            {
                signaling = null;
                LogHelper.LogError("Error connecting to signaling server: " + ex.Message);
            }
        }

        private void BtnTest_Click(object sender, RoutedEventArgs e)
        {
            //var trigger = txtTest.Text;
            //ws?.Send(SenderMessage.SerialMessage(trigger));
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            //if (!string.IsNullOrWhiteSpace(txtTrigger.Text))
            //{
            //	lstTriggerMap.Items.Add(txtTrigger.Text);
            //}
        }

        private void CallToChildThread()
        {
            while (isRun)
            {
                try
                {
                    if (ws != null && RTPServer.clients.Count <= 0)
                    {
                        if (RTPServer.clients.Count <= 0)
                        {
                            ws.Send("Hi");
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            //ws.Send("HandShake,TAGS,122.160.154.141,5003");
                            ws.Send("HandShake,TAGR," + SDPHelper.GetLocalIPAddress() + ",5003");
                            Thread.Sleep(1000);
                        }
                    }
                }
                catch (Exception Ex)
                {

                    UpdateLog(Ex.Message);

                }
            }
        }

        private void HandleSignalingMessage(MessageEventArgs e, string message)
        {
            Dispatcher.Invoke(() =>
            {

                if (e.IsBinary)
                {
                    if (waveProvider != null)
                        ProcessIncomingRTPPacket(e.RawData);

                }
                else if (message.StartsWith("Request"))
                {
                    UpdateLog("Message received: " + message);
                    var splitstr = message.Split(',');
                    if (splitstr[1] == "TAGR")
                    {
                        rTPServer.RegisterClient(splitstr[2], int.Parse(splitstr[3]));
                        //ws.Send("HandShake,TAGS,122.160.154.141,5003");
                        ws.Send("Request,TAGS," + SDPHelper.GetLocalIPAddress() + ",5003");
                        UpdateLog("Added client and created peer connection");
                        if (!lstClients.Items.Contains(splitstr[2]))
                        { 
                            lstClients.Items.Add(splitstr[2]);
                            if(!isStreamingStarted && ConnectedClicked)
                            {
                                StartStreaming();
                                StartListening();
                                isStreamingStarted = true;
                            }
                        }
                    }
                }
                else if (message.StartsWith("Disconnect"))
                {
                    UpdateLog("Message received: " + message);
                    var splitstr = message.Split(',');
                    rTPServer.DisconnectSingleClient(splitstr[2]);
                    if (lstClients.Items.Contains(splitstr[2]))
                    {
                        lstClients.Items.Remove(splitstr[2]);
                        if (lstClients.Items.Count == 0)
                        {
                            StopStreaming();
                            StopListening();
                            isStreamingStarted = false;
                        }
                    }
                    UpdateLog("Removed client " + splitstr[2]);
                }
                else if (message.StartsWith("SERVER_SHUTDOWN"))
                {
                    UpdateLog("Message received: " + message);
                    StopStreaming();
                    StopListening();
                    isStreamingStarted = false;
                    ConnectedClicked = false;
                    ws?.Close();
                    ws = null;
                    UpdateLog("Server Shutdown try reconnect after some time");
                }
                else if (message.StartsWith("Rec"))
                {
                    UpdateLog("Message received: " + message);
                }
            });
        }

        private void UpdateLog(string logData)
        {
            LogHelper.LogInfo(logData);
            Dispatcher.Invoke(() =>
            {
                lstLogs.Items.Add(logData);
            });
        }
		private void ClearLog()
		{
			//LogHelper.LogInfo(logData);
			Dispatcher.Invoke(() =>
			{
                if (lstLogs.Items.Count > 0) { 
                lstLogs.Items.Clear();
                }
			});
		}
		protected override void OnClosing(CancelEventArgs e)
        {
            StopStreaming();
            StopListening();
            isRun = false;
            
			isStreamingStarted = false;
            ConnectedClicked = false;
            childThread?.Join();
            if (ws!=null && ws.ReadyState==WebSocketState.Open)
            {
                ws.Send("Disconnect");
                ws?.Close();
                ws = null; 
            }
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            StopStreaming();
            StopListening();
            isStreamingStarted=false;
            ConnectedClicked=false;
			ClearLog();
			isRun = false;
            //childThread?.Join();
            //ws?.Close();
            //this.Close();
        }
        private void StartStreaming()
        {
            // Set up audio capture (microphone input)
            UpdateLog("Started stream");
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
                if (waveProvider != null)
                    waveProvider.AddSamples(audioData, 0, audioData.Length);
                ws.Send("Sender Data");
                //Console.WriteLine($"Received RTP packet with audio data: {audioData.Length} bytes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing RTP packet: {ex.Message}");
            }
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

            //Console.WriteLine("Disconnected from server.");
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
