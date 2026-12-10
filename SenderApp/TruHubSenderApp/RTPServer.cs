using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic;
using NAudio.Wave;


namespace TruecastPOCClient
{
    internal class RTPClient
    {

        private const int port = 5003;
        IPEndPoint remoteEndPoint;
        UdpClient udpClient = null;
        WebSocketSharp.WebSocket ws1;
        private bool IsRecive = false;

        public void InitConnection()
        {
            remoteEndPoint = new IPEndPoint(IPAddress.Any, port);
            udpClient = new UdpClient(port);
        }

        public void Start(WebSocketSharp.WebSocket ws)
        {
            ws1 = ws;
            if (udpClient == null)
                InitConnection();

            IsRecive = true;
            System.Threading.Thread registrationThread = new System.Threading.Thread(ReceiveRTPPackets);
            registrationThread.IsBackground = true; // So it doesn't block the main form
            registrationThread.Start();


        }



        public void ReceiveRTPPackets()
        {


            // Set up audio playback
            try
            {
				BufferedWaveProvider waveProvider = new BufferedWaveProvider(new WaveFormat(8000, 16, 1))
				{
					BufferDuration = TimeSpan.FromSeconds(1), // Adjust for low latency
					DiscardOnBufferOverflow = true // Prevent crashes when buffer overflows
				};
				WaveOutEvent waveOut = new WaveOutEvent();
                waveOut.Init(waveProvider);
                waveOut.Play();

                Console.WriteLine("Listening for audio stream...");

                while (IsRecive)
                {
                    try
                    {
                        byte[] rtpPacket = udpClient.Receive(ref remoteEndPoint);

                        // RTP packet header is 12 bytes, extract the audio payload
                        byte[] audioData = new byte[rtpPacket.Length - 12];
                        Buffer.BlockCopy(rtpPacket, 12, audioData, 0, audioData.Length);
                        //waveProvider.ClearBuffer();
                        // Add received audio data to the playback buffer
                        waveProvider.AddSamples(audioData, 0, audioData.Length);

                        Console.WriteLine(Encoding.UTF8.GetString(audioData));
                        ws1.Send("audioData Sender");
                    }
                    catch (Exception Ex)
                    {
						if (ws1.ReadyState == WebSocketSharp.WebSocketState.Open)
						{
							ws1.Send("audioData Sender disconnected");
						}
                        else
                        {
                            ws1.Connect();
                        }
					}
                }
            }
            catch (Exception Ex)
            {
                if (ws1.ReadyState == WebSocketSharp.WebSocketState.Open)
                {
                    ws1.Send("audioData Sender disconnected");
                }

            }

        }



        public void StopRTPPackets()
        {
            IsRecive = false;
        }
    }
    class RTPServer
    {
        private int port = 5003;
        private string clientIP = "127.0.0.1"; // Client IP address
        UdpClient udpClient = null;
        WaveInEvent waveIn;

        bool isConnected = false;

        public static List<IPEndPoint> clients = new List<IPEndPoint>(); // List to store client IP addresses

        enum TransferMode
        {
            Single,
            Multi
        }

        TransferMode transferMode = TransferMode.Single;

        public RTPServer()
        {

            transferMode = TransferMode.Multi;
            udpClient = new UdpClient();

        }

        public RTPServer(string pClientIP, int pPort)
        {
            clientIP = pClientIP;
            port = pPort;
            udpClient = new UdpClient();
        }

        public void Start()
        {


        }

        private void SendRTPPacket(byte[] audioData)
        {
            if (isConnected == false)
                return;
            // RTP Header (12 bytes)
            byte[] rtpPacket = new byte[12 + audioData.Length];

            // Basic RTP header fields
            rtpPacket[0] = 0x80; // Version, Padding, Extension, CSRC count
            rtpPacket[1] = 0x00; // Marker, Payload Type (dynamic for audio)

            // Copy the audio data into the RTP packet
            Buffer.BlockCopy(audioData, 0, rtpPacket, 12, audioData.Length);

            // Send the RTP packet over UDP

            udpClient.Send(rtpPacket, rtpPacket.Length);
        }

        private void SendRTPPacketToAll(byte[] audioData)
        {
            // RTP Header (12 bytes)
            byte[] rtpPacket = new byte[12 + audioData.Length];

            // Basic RTP header fields
            rtpPacket[0] = 0x80; // Version, Padding, Extension, CSRC count
            rtpPacket[1] = 0x00; // Marker, Payload Type (dynamic for audio)

            // Copy the audio data into the RTP packet
            Buffer.BlockCopy(audioData, 0, rtpPacket, 12, audioData.Length);

            // Send the RTP packet over UDP
            foreach (var client in clients)
            {
                udpClient.Send(rtpPacket, rtpPacket.Length, client);
            }
        }

        public void StartStreaming()
        {

            // Set up audio capture (microphone input)
            waveIn = new WaveInEvent();
            waveIn.WaveFormat = new WaveFormat(8000, 16, 1); // 8kHz, 16-bit, mono
            waveIn.DataAvailable += OnDataAvailable;
            //waveIn.DataAvailable += (sender, e) =>
            //{
            //    // Send each audio buffer as RTP packets
            //    SendRTPPacket(e.Buffer);
            //};

            Console.WriteLine("Starting  audio stream...");
            waveIn.StartRecording();

            Console.WriteLine("Press any key to stop...");
            //Console.ReadKey();



        }


        private void OnDataAvailable(object sender, WaveInEventArgs e)
        {
            // RTP Header (12 bytes)
            byte[] rtpPacket = new byte[12 + e.Buffer.Length];
            rtpPacket[0] = 0x80; // Version, padding, extension, CSRC count
            rtpPacket[1] = 0x00; // Marker, payload type

            // Copy audio data into the RTP packet
            Buffer.BlockCopy(e.Buffer, 0, rtpPacket, 12, e.Buffer.Length);
            //SendRTPPacket(e.Buffer);
            SendRTPPacketToAll(e.Buffer);

            
            // Send RTP packet to all clients
            //foreach (var client in clients)
            //{
            //    udpClient.Send(rtpPacket, rtpPacket.Length, client);
            //}
        }

        public void StopStreaming()
        {

            waveIn.StopRecording();
            udpClient.Close();
        }




        public void RegisterClient(string pClientIP, int pPort)
        {
            //IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(pClientIP), port);
            //lock (clients)
            //{
            //	if (!clients.Contains(remoteEndPoint))
            //	{
            //		clients.Add(remoteEndPoint);
            //	}
            //}
            IPEndPoint chkClient = new IPEndPoint(IPAddress.Parse(pClientIP), pPort);

            if (!clients.Contains(chkClient))
                clients.Add(new IPEndPoint(IPAddress.Parse(pClientIP), pPort));

        }

        public void ConnectSingle(string pClientIP, int pPort)
        {
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(clientIP), port);
            clients.Add(remoteEndPoint);
            udpClient.Connect(remoteEndPoint);
            isConnected = true;

        }

        public void DisconnectSingle()
        {
            isConnected = false;
            clients.Clear();
            udpClient.Close();
        }
		public void DisconnectSingleClient(string pClientIP)
		{
			IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(pClientIP), 5003);
            if (!clients.Contains(remoteEndPoint)) 
            {
				clients.Remove(remoteEndPoint);
			}
            if (clients == null || clients.Count == 0)
            {
                isConnected = false;

                udpClient.Close();
            }
		}
	}
}
