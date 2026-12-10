using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using NAudio.Wave;
using Microsoft.Extensions.Logging;

namespace TruecastPOCClient
{   

    class RTPServer
    {
        private  int port = 5004;
        private  string clientIP = "127.0.0.1"; // Client IP address
        UdpClient udpClient = null;
        WaveInEvent waveIn;

        bool isConnected=false;

        public static List<IPEndPoint> clients = new List<IPEndPoint>(); // List to store client IP addresses

        enum TransferMode { 
        Single,
        Multi
        }

        TransferMode transferMode = TransferMode.Single;

        public RTPServer() {

            transferMode = TransferMode.Multi;
            udpClient = new UdpClient();

        }

        public RTPServer(string pClientIP,int pPort)
        {
            clientIP = pClientIP;
            port = pPort;
            udpClient = new UdpClient();
        }

        public void Start() { 
            
        
        }

        private  void SendRTPPacket(byte[] audioData)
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
                udpClient.Send(rtpPacket, rtpPacket.Length,client);
            }
        }

        public  void StartStreaming()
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

        public void StopStreaming() {
            
            waveIn.StopRecording();
            udpClient.Close();
        }




        public void RegisterClient(string pClientIP, int pPort)
        {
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
    }
}
