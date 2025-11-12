namespace EphemeralFileManager.Models
{
    public class MonitoredFolder
    {
        public required string Path { get; set; }
        public required CleanupRule Rule { get; set; }
    }
}
