using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruecastSignalServer
{
    internal static class SignallingClientManager
    {

        static List<SignallingClient> signallingClients = new List<SignallingClient>();
       
       

        public static void LoadClient() {


            signallingClients.Add(new SignallingClient { ClientIP = "", ClientSecret = "", ClientId = "", ClientPort = "", clientType= SignallingClient.SignalClientType.Sender});
           

        
        }

        public static SignallingClient? GetClientById(string id) {
            //change Ankit
            return signallingClients.FirstOrDefault(i => i.ClientId == id)!=null? signallingClients.FirstOrDefault(i => i.ClientId == id):null;

        }
		public static List<SignallingClient> GetReceivers()
		{
            //change Ankit
            List<SignallingClient> lstClient = new();
			lstClient = signallingClients.Where(i=>i.clientType==SignallingClient.SignalClientType.Reciever).ToList();
            if (lstClient != null && lstClient.Count > 0) {
				return lstClient;
			}
            else
            {
                lstClient = new List<SignallingClient>();
                return lstClient;
            }
		}
		public static void AddClient(SignallingClient signallingClient) 
        {
            //change ankit Added if condition
            if (!signallingClients.Contains(signallingClient))
            {
                signallingClients.Add(signallingClient);
                Console.WriteLine("Added new client" + signallingClient.ClientId);
                Console.WriteLine(signallingClients.Count());
            }            
        }

        public static List<SignallingClient> GetSenders() { 
        
            return signallingClients.Where(i=>i.clientType== SignallingClient.SignalClientType.Sender).ToList();
        }

        public static void RemoveClient(string ID) {

            SignallingClient client= GetClientById(ID);
            Console.WriteLine("Removing client" + ID);
			//change Ankit
			if (client!=null)
            signallingClients.Remove(client);
            Console.WriteLine(signallingClients.Count());
        }

    }

    public class SignallingClient
    { 
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string ClientIP { get; set; } = string.Empty;
        public string ClientPort { get; set; } = string.Empty;

        public enum SignalClientType
        { 
            Sender,
            Reciever,
            Recorder,
            None
        }

        public SignalClientType clientType= SignalClientType.None;

        public SignallingClient() { }

    }
}
