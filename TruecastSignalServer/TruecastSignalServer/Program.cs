using System;
using System.Net;
using TruecastSignalServer;
using WebSocketSharp;
using WebSocketSharp.Server;

class Program
{
	private static WebSocketServer wss;

	static void Main(string[] args)
	{
		Console.WriteLine("Enter IP for WebSocket:");
		string socketip = Console.ReadLine();

		bool isIP = false;
		LogHelper.InitLogging();
		IPAddress iPAddress = null;

		if (string.IsNullOrEmpty(socketip))
		{
			LogHelper.LogDebug("No IP entered, using default.");
			socketip = "localhost";
		}
		else if (IPAddress.TryParse(socketip, out iPAddress))
		{
			isIP = true;
		}

		// Create a WebSocket server
		if (isIP)
		{
			wss = new WebSocketServer(iPAddress, 8000);
		}
		else
		{
			wss = new WebSocketServer(string.Format("ws://{0}:8080", socketip));
		}

		// Add the signaling behavior to the WebSocket server
		wss.AddWebSocketService<SignalingServer>("/signaling");

		// Start the WebSocket server
		wss.Start();
		LogHelper.LogDebug($"Signaling server started on ws://{socketip}:8080/signaling");

		// Handle shutdown events
		AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
		Console.CancelKeyPress += (sender, e) =>
		{
			e.Cancel = true; // Prevent immediate termination
			OnProcessExit(sender, e); // Gracefully shutdown
		};

		// Keep the server running
		Console.ReadLine();

		// Stop the server when finished
		ShutdownServer();
	}

	private static void OnProcessExit(object sender, EventArgs e)
	{
		Console.WriteLine("Shutting down server...");
		ShutdownServer();
	}

	private static void ShutdownServer()
	{
		if (wss != null && wss.IsListening)
		{
			// Notify all clients about the server shutdown
			BroadcastShutdownMessage();

			// Stop the server
			wss.Stop();
			LogHelper.LogDebug("Signaling server stopped.");
		}
	}

	private static void BroadcastShutdownMessage()
	{
		foreach (var path in wss.WebSocketServices.Paths)
		{
			var service = wss.WebSocketServices[path];
			service.Sessions.Broadcast("SERVER_SHUTDOWN: The server is shutting down.");
		}
		Console.WriteLine("Shutdown message sent to all clients.");
	}
}
