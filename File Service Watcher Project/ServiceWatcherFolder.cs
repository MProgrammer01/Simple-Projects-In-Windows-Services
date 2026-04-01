using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace FileServiceWatcherProject
{
    public partial class ServiceWatcherFolder : ServiceBase
    {
        
        private string logDirectory;
        

        public ServiceWatcherFolder()
        {
            InitializeComponent();
            logDirectory = ConfigurationManager.AppSettings["LogDirectory"];

            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                logDirectory = @"D:\learn_c++\learn_c++\Windows Services\FileServiceWatcherProject\ServiceLogs";
            }
            Directory.CreateDirectory(logDirectory);
            
        }

        
        protected override void OnStart(string[] args)
        {
            LogServiceEvent("Service Started");

            clsFilesManager.CopyFilesToNewFolder();

        }

        protected override void OnStop()
        {
            LogServiceEvent("Service Stopped");
            clsFilesManager.Clear();
        }

        public void StartInConsole()
        {
            OnStart(null); 
            Console.WriteLine("Press Enter to stop the service...");
            Console.ReadLine();
            OnStop();
            Console.ReadKey();

        }

        private void LogServiceEvent(string message)
        {
            string logFilePath = Path.Combine(logDirectory, "ServiceStateLog.txt");
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n";
            File.AppendAllText(logFilePath, logMessage);

            if (Environment.UserInteractive)
            {
                Console.WriteLine(logMessage);
            }

        }
    }
}
