using TruecastPOCClient;

using System;
using WebSocketSharp;
using Microsoft.MixedReality.WebRTC;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using NAudio.Wave;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;

namespace TruecastSender
{
    public partial class WinFormSender : Form
    {

        private WebSocket ws;

        WebRTCSignalingClient signaling;

        string tag = "TAGR";

        bool isRun = true;
        string fqdn = "localhost";

        bool isStreamingStarted = false;

        RTPServer rTPServer = null;

        Thread childThread;

        UdpClient udpClient = null;
        WaveInEvent waveIn;

        public WinFormSender()
        {
            InitializeComponent();
            rTPServer = new RTPServer();
            LogHelper.InitLogging();
        }



        private void btnstart_Click(object sender, EventArgs e)
        {
            if (ws != null & isStreamingStarted == false)
            {
                UpdateLog("started stream");
                rTPServer.RegisterClient("127.0.0.1", 5000);
                rTPServer.StartStreaming();
                isStreamingStarted = true;
            }

        }

        private void btnStop_Click(object sender, EventArgs e)
        {

            isRun = false;
            this.Close();
        }

        private void WinFormSender_FormClosed(object sender, FormClosedEventArgs e)
        {
            isRun = false;
        }

        private void WinFormSender_Load(object sender, EventArgs e)
        {


        }

        private void CallToChildThread()
        {

            while (isRun)
            {
                while (ws != null && (RTPServer.clients.Count <= 0))
                {
                    ws.Send("Hi");
                    Thread.Sleep(1000);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                //signaling = new WebRTCSignalingClient(string.Format("ws://{0}:8080/signaling", txtSigIP.Text), WebRTCSignalingClient.TruecastClientMode.Sender,ref rTPServer);

                LogHelper.LogInfo("Server Started");
                btnstart.Enabled = true;

                ws = new WebSocket(string.Format("ws://{0}:8080/signaling", txtSigIP.Text));


                ws.OnMessage += (sender, e) => HandleSignalingMessage(e.Data);
                ws.Connect();

                if (ws.ReadyState == WebSocketState.Open)
                {
                    isRun = true;
                    ThreadStart childref = new ThreadStart(CallToChildThread);
                    Console.WriteLine("In Main: Creating the Child thread");
                    childThread = new Thread(childref);
                    childThread.Start();

                    ws.Send(SenderMessage.RegisterMessage(tag));
                }
                else throw new Exception();


            }
            catch (Exception ex)
            {
                signaling = null;
                LogHelper.LogError("Error connecting to Signalling Server " + ex.Message);
            }
        }

        private void HandleSignalingMessage(string message)
        {
            // Handle SDP offers/answers and ICE candidates

            //Console.WriteLine("Message Recived" + message);
            LogHelper.LogInfo("Message Recived" + message);

            if (message.StartsWith("Request")) // Request,Tag,IP,Port
            {
                var splitstr = message.Split(',');

                if (rTPServer != null)
                {


                    //IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(splitstr[1]), port);


                    UpdateLog("Added Client and Created peer connection");
                    rTPServer.RegisterClient(splitstr[2], int.Parse(splitstr[3]));
                    //rTPServer.ConnectSingle(splitstr[2], int.Parse(splitstr[3]));



                }
                //StartSender(splitstr[2], int.Parse(splitstr[3]));
            }
            else if (message.StartsWith("Disconnect"))
            {
                this.Invoke(new MethodInvoker(delegate ()
                {
                    lstClients.Items.Clear();

                    //Access your controls
                }));
                rTPServer.DisconnectSingle();
                UpdateLog("Removed Client");
            }
        }

        public void UpdateClients(string clientIp)
        {
            this.Invoke(new MethodInvoker(delegate ()
            {
                lstClients.Items.Add(clientIp);
                //Access your controls
            }));

        }

        public void UpdateLog(string logdata)
        {
            LogHelper.LogInfo(logdata);

            this.Invoke(new MethodInvoker(delegate ()
            {
                listBox1.Items.Add(logdata);
                //Access your controls
            }));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var translationlist = listBox2.Items.OfType<string>();

            foreach (var translation in translationlist) { 
            
                //if(textBox2.Text.Contains(translation))
                    ws.Send(SenderMessage.SerialMessage(translation.Split("=")[1]));
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox2.Items.Add(textBox1.Text);
        }
    }
}
