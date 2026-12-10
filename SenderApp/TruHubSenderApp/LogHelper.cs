using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruecastSender
{
    internal class LogHelper
    {
        static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        public static void InitLogging()
        {
            LogManager.Setup().LoadConfigurationFromFile("nlog.config");
            //LogManager.LoadConfiguration("nlog.config");
            logger = LogManager.GetCurrentClassLogger();
            logger.Debug("Starting up");
            logger.Debug("Shutting down");
            //Console.ReadLine();

        }

        public static void LogInfo(string info)
        { 
            logger.Info(info);
        }

        public static void LogDebug(string info)
        {
            logger.Debug(info);
        }

        public static void LogError(string info)
        {
            logger.Debug(info);
        }
    }
}
