using EphemeralFileManager.Models;
using System;
using System.IO;
using System.Text.Json;

namespace EphemeralFileManager.Services
{
    public class ConfigurationService
    {
        private readonly string _configFilePath;

        public ConfigurationService()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolderPath = Path.Combine(appDataPath, "EphemeralFileManager");
            Directory.CreateDirectory(appFolderPath);
            _configFilePath = Path.Combine(appFolderPath, "config.json");
        }

        public Configuration LoadConfiguration()
        {
            try
            {
                if (!File.Exists(_configFilePath))
                {
                    return new Configuration();
                }

                var json = File.ReadAllText(_configFilePath);
                return JsonSerializer.Deserialize<Configuration>(json) ?? new Configuration();
            }
            catch (Exception ex)
            {
                // In a real application, you would log this exception
                Console.WriteLine($"Error loading configuration: {ex.Message}");
                return new Configuration();
            }
        }

        public void SaveConfiguration(Configuration config)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                // In a real application, you would log this exception
                Console.WriteLine($"Error saving configuration: {ex.Message}");
            }
        }
    }
}
