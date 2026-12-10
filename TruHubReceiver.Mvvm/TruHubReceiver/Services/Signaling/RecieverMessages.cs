using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruHubReceiver.Services.Signaling
{
    internal class RecieverMessages
    {

        public static string RegisterMessages(string tagid) {

            return String.Format("RCV,REG,{0}",tagid);
        }

        public static string ConnectMessages(string tagid, string ip, string port)
        {

            return String.Format("RCV,CON,{0},{1},{2}", tagid, ip, port);
        }

        public static string DisconnectMessages(string tagid)
        {

            return String.Format("RCV,DIS,{0},{1},{2}", tagid);
        }
    }
}
