using System;
using WebSocketSharp;
using Microsoft.MixedReality.WebRTC;
using System.Xml.Linq;
using TruecastPOCClient;
using System.Net.Sockets;
using System.Net;

class WebRTCSignalingClient
{
    private WebSocket ws;
    private PeerConnection peerConnection;

  

    RTPServer rTPServer=null;

   

    public enum TruecastClientMode
    {
        Sender,
        Reciever,
        None
    }

    TruecastClientMode clientMode = TruecastClientMode.None;

    public WebRTCSignalingClient(string signalingServerUrl, PeerConnection peerConnection)
    {
        this.peerConnection = peerConnection;
      
        

        // Initialize WebSocket connection to the signaling server
        ws = new WebSocket(signalingServerUrl);
        

        ws.OnMessage += (sender, e) => HandleSignalingMessage(e.Data);
        ws.Connect();
    }

    bool gotReponse = false;

    public bool isAnyClient()
    {

        return gotReponse;
    }


    public WebRTCSignalingClient(string signalingServerUrl, TruecastClientMode pClientMode,ref RTPServer pRTPServer)
    {
        //this.peerConnection = peerConnection;

        clientMode=pClientMode;
        rTPServer = pRTPServer;
        // Initialize WebSocket connection to the signaling server
        ws = new WebSocket(signalingServerUrl);


        ws.OnMessage += (sender, e) => HandleSignalingMessage(e.Data);
        ws.Connect();


    }

    private void HandleSignalingMessage(string message)
    {
        // Handle SDP offers/answers and ICE candidates

        Console.WriteLine("Message Recived"+message);

        string messageType = GetMessageType(message);
        if (messageType == "offer")
        {
            //var offer = SdpMessage.Parse(message);
            //peerConnection.SetRemoteDescriptionAsync(offer);
            //var answer = peerConnection.CreateAnswer();
            //SendSignalingMessage(answer.Content);


            SdpMessage sdpMessage = new SdpMessage();
            sdpMessage.Content = message;
            peerConnection.SetRemoteDescriptionAsync(sdpMessage);
            peerConnection.CreateAnswer();

        }
        else if (messageType == "answer")
        {
            //var answer = SdpMessage.Parse(message);
            //peerConnection.SetRemoteDescriptionAsync(answer);
            SdpMessage sdpMessage = new SdpMessage();
            sdpMessage.Content = message;
            peerConnection.SetRemoteDescriptionAsync(sdpMessage);

        }
        else if (messageType == "candidate")
        {
            //var candidate = IceCandidate.Parse(message);
            //peerConnection.AddIceCandidate(candidate);
            IceCandidate iceCandidate = new IceCandidate();
            iceCandidate.Content = message;
            peerConnection.AddIceCandidate(iceCandidate);
        }
        else if (message.StartsWith("Request")) // Request,Tag,IP,Port
        { 
            var splitstr=message.Split(',');
            gotReponse = true;
            if (rTPServer != null)
            {
                rTPServer.ConnectSingle(splitstr[2], int.Parse(splitstr[3]));
            }
            //StartSender(splitstr[2], int.Parse(splitstr[3]));
        }
       

    }

    public void SendSignalingMessage(string message)
    {
        ws.Send(message);
    }

    public void SendOffer()
    {
        var offer = peerConnection.CreateOffer();

         
        // Prepare the SDP offer message

        //SendSignalingMessage(offer.Content);
    }

    private void PeerConnection_LocalSdpReadytoSend(SdpMessage message)
    {
        var offerMessage = $"{{ \"type\": \"offer\", \"sdp\": \"{message.Content}\" }}";
        Console.WriteLine($"SDP Offer created:\n{message.Content}");

        // Send the SDP offer to the signaling server via WebSocket
        SendSignalingMessage(offerMessage);
    }

    public void CloseConnection()
    { 
        
        
    }

    private string GetMessageType(string message)
    {
        // Extract the message type from the JSON (simplified)
        if (message.Contains("\"type\":\"offer\"")) return "offer";
        if (message.Contains("\"type\":\"answer\"")) return "answer";
        if (message.Contains("\"type\":\"candidate\"")) return "candidate";
        return string.Empty;
    }

    internal void SendIceCandidate(IceCandidate candidate)
    {
        System.Console.WriteLine(candidate.Content);
    }
    public class SDPHelper
    {
        public static string GetLocalIPAddress()
        {
            string localIP = string.Empty;

            // Get the list of all available network interfaces
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                // Check if the address is IPv4 and not a loopback address
                if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                {
                    localIP = ip.ToString();
                    break;
                }
            }

            if (string.IsNullOrEmpty(localIP))
            {
                throw new Exception("No network adapters with an IPv4 address in the system!");
            }

            return localIP;
        }
    }




    public void StartSender(string ip,int port)
    {
        if (clientMode == TruecastClientMode.Sender && rTPServer == null)
        {
            rTPServer = new RTPServer(ip,port);
            rTPServer.StartStreaming();
        }
    }
}
