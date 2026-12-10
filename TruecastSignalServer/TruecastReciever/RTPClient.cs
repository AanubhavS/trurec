using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.VisualBasic;
using NAudio.Wave;

namespace TruecastPOCClient
{
    internal class RTPClient
    {
        private const int port = 5004;
        IPEndPoint remoteEndPoint;
        UdpClient udpClient=null;

        private bool IsRecive = false;

        public void InitConnection()
        {
            remoteEndPoint = new IPEndPoint(IPAddress.Any, port);
            udpClient = new UdpClient(port);
        }

        public void Start()
        {
            if(udpClient==null)
            InitConnection();
            
            IsRecive = true;
            System.Threading.Thread registrationThread = new System.Threading.Thread(ReceiveRTPPackets);
            registrationThread.IsBackground = true; // So it doesn't block the main form
            registrationThread.Start();
            

        }

       

        public void ReceiveRTPPackets()
        {
           

            // Set up audio playback
            BufferedWaveProvider waveProvider = new BufferedWaveProvider(new WaveFormat(8000, 16, 1));
            waveProvider.BufferDuration = TimeSpan.FromSeconds(5); // Buffer duration
            WaveOutEvent waveOut = new WaveOutEvent();
            waveOut.Init(waveProvider);
            waveOut.Play();

            Console.WriteLine("Listening for audio stream...");

            while (IsRecive)
            {
                byte[] rtpPacket = udpClient.Receive(ref remoteEndPoint);

                // RTP packet header is 12 bytes, extract the audio payload
                byte[] audioData = new byte[rtpPacket.Length - 12];
                Buffer.BlockCopy(rtpPacket, 12, audioData, 0, audioData.Length);

                // Add received audio data to the playback buffer
                waveProvider.AddSamples(audioData, 0, audioData.Length);

                Console.WriteLine(Encoding.UTF8.GetString(audioData));
            }
        }



        public void StopRTPPackets()
        { 
            IsRecive = false;
        }
    }
}
