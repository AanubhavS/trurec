using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TruecastSender
{
    internal class SenderMessage
    {


        public static string RegisterMessage(string tag, string ip)
        {
            return String.Format("SND,REG,{0},{1}", tag, ip);        
        }

        public static string ReqInfoMessage(string tag)
        {
            return String.Format("SND,INF,{0}", tag);
        }

        public static string SerialMessage(string command)
        {
            // SOP,A,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,0
            return String.Format("SND,SRL,{0}",command);        
        }
    }
}
