
using NLog;

using System;
using System.Collections.Generic;
//using System.Net.WebSockets;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace TruecastSignalServer
{
    
   

    class SignalingServer : WebSocketBehavior
    {
        // Keep track of connected clients
        private static Dictionary<string, WebSocket> clients = new Dictionary<string, WebSocket>();

        string SenderTag = "TAGS";
        string RecieverTag = "TAGR";

        string SenderID = "";
       
       

       
      

        protected override void OnOpen()
        {
            Console.WriteLine($"Request to Add Client : {ID}");
            //clients.Add(ID, Context.WebSocket);
           
            
            bool isAddClient = true;

            //if (Context.WebSocket.Origin.EndsWith(SenderTag))
            //{
            //    SenderID = ID;
            //    isAddClient = true;
            //    Console.WriteLine($"Adding Sender: {ID}");
            //}
            //else if (Context.WebSocket.Origin == RecieverTag)
            //{
            //    isAddClient= true;
            //    Console.WriteLine($"Adding Reciver: {ID}");
            //}

            if (isAddClient)
            {
                Console.WriteLine($"Client connected: {ID}");
                clients.Add(ID, Context.WebSocket);

			}
            else
            {
                Console.WriteLine($"Client connection Refused: {ID}");
            }
        }
		//Change By Ankit
		private void BroadcastToClients(string senderId, byte[] data)
		{
			try
			{
				// Retrieve the sender's role
				var sender = SignallingClientManager.GetClientById(senderId);

				if (sender == null)
				{
					Console.WriteLine($"Sender not registered: {senderId}");
					return;
				}

				if (sender.clientType == SignallingClient.SignalClientType.Sender)
				{
					// Senders broadcast to all receivers
					var receivers = SignallingClientManager.GetReceivers();
					if (receivers!=null && receivers.Count>0)
					{
						foreach (var receiver in receivers)
						{
							if (clients.TryGetValue(receiver.ClientId, out var clientWebSocket))
							{
								clientWebSocket.Send(data);
								Console.WriteLine($"Sent data from sender {senderId} to receiver {receiver.ClientId}");
							}
						} 
					}
				}
				else if (sender.clientType == SignallingClient.SignalClientType.Reciever)
				{
					// Receivers send data only to the sender(s)
					var senders = SignallingClientManager.GetSenders();
					if (senders!=null && senders.Count>0)
					{
						foreach (var senderClient in senders)
						{
							if (clients.TryGetValue(senderClient.ClientId, out var clientWebSocket))
							{
								clientWebSocket.Send(data);
								Console.WriteLine($"Sent data from receiver {senderId} to sender {senderClient.ClientId}");
							}
						} 
					}
				}
				else
				{
					Console.WriteLine($"Unknown role for client {senderId}");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error broadcasting data: {ex.Message}");
			}
		}

		//private void BroadcastToOtherClients(byte[] data)
		//{
		//	// Get the unique identifier for the current sender (e.g., based on IP address or client ID)
		//	string senderKey = ID;  // Assuming `ID` is the key associated with the client in the `clients` dictionary

		//	// Iterate through all clients and send the data, excluding the sender
		//	foreach (var client in clients.Where(c => c.Key != senderKey))
		//	{
		//		try
		//		{
		//                  //Context.WebSocket.Send(data);
		//			client.Value.Send(data);  // Send the data to each client

		//                  Console.WriteLine($"Sent message to client {client.Key}");
		//		}
		//		catch (Exception ex)
		//		{
		//			Console.WriteLine($"Error sending to client {client.Key}: {ex.Message}");
		//		}
		//	}
		//}
		//Change By Ankit
		protected override void OnMessage(MessageEventArgs e)
        {
            
			//Change By Ankit
			if (e.IsBinary) {
				BroadcastToClients(ID, e.RawData);
			}
			//Change By Ankit
			if (e.Data.Contains("Hi"))
            {
				Console.WriteLine($"Message received from {ID}: {e.Data}");
				SenderID = ID;
            }
            else if (e.Data.StartsWith("SND"))
            {
				Console.WriteLine($"Message received from {ID}: {e.Data}");
				var data = e.Data.Split(",");
                if (data[1] == "REG")
                {
                    SignallingClient signallingClient = new SignallingClient();
                    signallingClient.ClientId = ID;
                    signallingClient.clientType= SignallingClient.SignalClientType.Sender;
                    signallingClient.ClientSecret = data[2];
					signallingClient.ClientIP = data[3];
                    SignallingClientManager.AddClient(signallingClient);
					
				}
            }
            else if (e.Data.StartsWith("RCV"))
            {
				Console.WriteLine($"Message received from {ID}: {e.Data}");
				var data=e.Data.Split(",");

                if (data[1] == "REG")
                {
                    SignallingClient signallingClient = new SignallingClient();
                    signallingClient.ClientId = ID;
                    signallingClient.clientType = SignallingClient.SignalClientType.Reciever;
                    signallingClient.ClientSecret = data[2];

                    SignallingClientManager.AddClient(signallingClient);
                    //Change By Ankit
                    List<SignallingClient> signaling = SignallingClientManager.GetSenders();
                    if (signaling == null || signaling.Count <= 0)
                    {
                        Context.WebSocket.Send("TAGN");
                    }
                    
					//Change By Ankit   

				}

			}
			else 
			{
				Console.WriteLine(e.Data);
			}


			// Broadcast message to all clients except the sender
			foreach (var client in clients)
            {
                if (client.Key != ID)
                {
                    client.Value.Send(e.Data);
                }
            }
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Console.WriteLine($"Client disconnected: {ID}");           

            clients.Remove(ID);

            SignallingClientManager.RemoveClient(ID);

        }
    }

    

}
