namespace EphemeralFileManager.Models
{
    public class CleanupRule
    {
        public int AgeThresholdDays { get; set; }
        public CleanupAction Action { get; set; }
        public string? ArchiveActionPath { get; set; }
    }

    public enum CleanupAction
    {
        MoveToRecycleBin,
        MoveToArchive,
        DeletePermanently
    }
}
