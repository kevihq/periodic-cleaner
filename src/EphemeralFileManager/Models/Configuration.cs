using System.Collections.Generic;

namespace EphemeralFileManager.Models
{
    public class Configuration
    {
        public List<MonitoredFolder> MonitoredFolders { get; set; } = new List<MonitoredFolder>();
    }
}
