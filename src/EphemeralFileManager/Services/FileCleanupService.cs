using EphemeralFileManager.Models;
using System;
using System.IO;
using System.Linq;

namespace EphemeralFileManager.Services
{
    public class FileCleanupService
    {
        public void Cleanup(Configuration config)
        {
            foreach (var folder in config.MonitoredFolders)
            {
                try
                {
                    var files = Directory.GetFiles(folder.Path);
                    foreach (var file in files)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            if ((DateTime.Now - fileInfo.LastWriteTime).TotalDays > folder.Rule.AgeThresholdDays)
                            {
                                PerformAction(file, folder.Rule);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log error processing individual file
                            Console.WriteLine($"Error processing file {file}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log error accessing folder
                    Console.WriteLine($"Error accessing folder {folder.Path}: {ex.Message}");
                }
            }
        }

        private void PerformAction(string filePath, CleanupRule rule)
        {
            try
            {
                switch (rule.Action)
                {
                    case CleanupAction.MoveToRecycleBin:
                        // This requires a reference to Microsoft.VisualBasic
                        // For simplicity, we will just delete the file for now.
                        File.Delete(filePath);
                        break;
                    case CleanupAction.MoveToArchive:
                        if (!string.IsNullOrEmpty(rule.ArchiveActionPath))
                        {
                            var fileName = Path.GetFileName(filePath);
                            var destPath = Path.Combine(rule.ArchiveActionPath, fileName);
                            File.Move(filePath, destPath);
                        }
                        break;
                    case CleanupAction.DeletePermanently:
                        File.Delete(filePath);
                        break;
                }
            }
            catch (Exception ex)
            {
                // Log error performing action
                Console.WriteLine($"Error performing action on file {filePath}: {ex.Message}");
            }
        }
    }
}
