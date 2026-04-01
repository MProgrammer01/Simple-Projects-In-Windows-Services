using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileServiceWatcherProject
{
    public static class clsFilesManager
    {

        static string OldFolderPath;
        static string NewFolderPath;
        static FileSystemWatcher fileWatcher;

        public static void CopyFilesToNewFolder()
        {
            OldFolderPath = ConfigurationManager.AppSettings["OldFolderPath"];
            NewFolderPath = ConfigurationManager.AppSettings["NewFolderPath"];

            if (string.IsNullOrWhiteSpace(OldFolderPath))
            {
                OldFolderPath = @"D:\learn_c++\learn_c++\Windows Services\FileServiceWatcherProject\OldFolder";
            }

            if (string.IsNullOrWhiteSpace(NewFolderPath))
            {
                NewFolderPath = @"D:\learn_c++\learn_c++\Windows Services\FileServiceWatcherProject\NewFolder";
            }

            Directory.CreateDirectory(OldFolderPath);
            Directory.CreateDirectory(NewFolderPath);

            fileWatcher = new FileSystemWatcher
            {
                Path = OldFolderPath,
                Filter = "*.*",
                EnableRaisingEvents = true,
                IncludeSubdirectories = false
            };

            fileWatcher.Created += OnFileCreated;

        }

        static void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                Task.Delay(50).Wait();
                // Generate GUID and prepare new file name
                string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(e.Name)}";
                string destinationFile = Path.Combine(NewFolderPath, newFileName);

                // Move and rename the file
                File.Move(e.FullPath, destinationFile);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing file: {e.FullPath}. Exception: {ex.Message}");
            }
        }

        public static void Clear()
        {
            fileWatcher.EnableRaisingEvents = false;
            fileWatcher.Dispose();
        }
    }
}
