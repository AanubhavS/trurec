using System.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruHubReceiver.Services
{
    internal class ConfigManager
    {

        public ConfigManager() {

            

        }

        public string GetTag()
        {
            string tag = ConfigurationManager.AppSettings["tag"];
            return tag;
        }



    }
}
