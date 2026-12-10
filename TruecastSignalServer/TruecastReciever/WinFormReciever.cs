using System;
using WebSocketSharp;
using Microsoft.MixedReality.WebRTC;
using static WebRTCSignalingClient;
using TruecastPOCClient;
using TruecastSender;
using System.Collections.Generic;

namespace TruecastReciever
{
    public partial class WinFormReciever : Form
    {
        private WebSocket ws;
        RTPClient rTPClient = null;

        string tag = "TAGR";


        public WinFormReciever()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (rTPClient == null)
            {
                rTPClient = new RTPClient();

            }

            rTPClient.Start();


        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (rTPClient == null)
            {
                return;

            }

            rTPClient.StopRTPPackets();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            ws = new WebSocket(string.Format("ws://{0}:8080/signaling", textBox1.Text));

            ws.OnMessage += (sender, e) => HandleSignalingMessage(e.Data);
            ws.Connect();
            ws.Send(RecieverMessages.RegisterMessages(tag));

        }

        private void HandleSignalingMessage(string message)
        {
            // Handle SDP offers/answers and ICE candidates

            Console.WriteLine("Message Recived" + message);
            if (message.StartsWith("Hi"))
            {
                ws.Send("Request,TAGR," + SDPHelper.GetLocalIPAddress() + ",5004");
            }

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
            serialComm.Init();
            serialComm.OpenPort();

            if (serialComm.IsOpen)
            {
                serialComm.WriteData(preset.TriggerOn);
                Thread.Sleep(preset.duration);
                serialComm.WriteData(preset.TriggerOFF);
            }
            else {
                MessageBox.Show(String.Format("{0} Recieved. Fail to Open Com port {1}", preset.Preset,preset.ComPort));

            }
        }

        private void WinFormReciever_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ws != null)
                ws.Send("Disconnect");
        }

        private void grpPreset_Enter(object sender, EventArgs e)
        {

        }

        private void WinFormReciever_Load(object sender, EventArgs e)
        {
            ConfigManager configManager = new ConfigManager();

            tag = configManager.GetTag();

            PresetConfigManager.InitPreset();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var source=sender as Button;

            WinFormTrigger trigger = new WinFormTrigger();
            trigger.SetPreset(source.Text);
            trigger.Show();

        }
    }
}
