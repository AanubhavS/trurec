using System;
using WebSocketSharp; // Import WebSocketSharp
using Microsoft.MixedReality.WebRTC;

class WebRTCSignaling
{
    private WebSocket ws;
    private PeerConnection peerConnection;

    public WebRTCSignaling(string signalingServerUrl, PeerConnection peerConnection)
    {
        this.peerConnection = peerConnection;

        // Initialize WebSocket connection to the signaling server
        ws = new WebSocket(signalingServerUrl);

        // Set up WebSocket event handlers
        ws.OnMessage += (sender, e) => HandleSignalingMessage(e.Data);
        ws.OnOpen += (sender, e) => Console.WriteLine("Connected to signaling server.");
        ws.OnError += (sender, e) => Console.WriteLine("Error: " + e.Message);
        ws.OnClose += (sender, e) => Console.WriteLine("Disconnected from signaling server.");

        // Start WebSocket connection
        ws.Connect();
    }

    private void HandleSignalingMessage(string message)
    {
        // Handle incoming SDP offers/answers and ICE candidates
        if (message.StartsWith("offer"))
        {
            SdpMessage offer = new SdpMessage();
            offer.Content= message;           
            
            peerConnection.SetRemoteDescriptionAsync(offer);
            var answer = peerConnection.CreateAnswer();
            SendSignalingMessage(answer);
        }
        else if (message.StartsWith("answer"))
        {
            var answer = SdpMessage.Parse(message);
            peerConnection.SetRemoteDescriptionAsync(answer);
        }
        else if (message.StartsWith("candidate"))
        {
            var candidate = IceCandidate.Parse(message);
            peerConnection.AddIceCandidate(candidate);
        }
    }

    public void SendSignalingMessage(string message)
    {
        // Send signaling messages to the server
        ws.Send(message);
    }

    public void SendOffer()
    {
        // Create an SDP offer and send it to the other peer
        var offer = peerConnection.CreateOffer();
        SendSignalingMessage(offer.Content);
    }

    public void SendIceCandidate(IceCandidate candidate)
    {
        // Send ICE candidate to the other peer
        string message = $"candidate:{candidate.Content}";
        SendSignalingMessage(message);
    }
}
