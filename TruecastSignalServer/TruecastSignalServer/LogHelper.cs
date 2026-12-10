using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruecastSignalServer
{
    internal class LogHelper
    {
        static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        public static void InitLogging()
        {

            LogManager.LoadConfiguration("nlog.config");
            logger = LogManager.GetCurrentClassLogger();
            //logger.Debug("Starting up");
            //logger.Debug("Shutting down");
            //Console.ReadLine();

        }

        public static void LogInfo(string info)
        { 
            logger.Info(info);
            Console.WriteLine(info);
        }

        public static void LogDebug(string info)
        {
            logger.Debug(info);
            Console.WriteLine(info);
            
        }

        public static void LogError(string info)
        {
            logger.Error(info);
            Console.WriteLine(info);
        }
    }
}
