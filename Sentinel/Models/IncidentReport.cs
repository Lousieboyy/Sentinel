using System.ComponentModel.DataAnnotations;

namespace Sentinel.Models
{
    public enum IncidentStatus { Pending, Investigating, Resolved, Dismissed }
    public enum SeverityLevel { Low, Medium, High, Critical }

    public class IncidentReport
    {
        [Key] // Tells EF Core this is the Primary Key (Auto-incrementing)
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "General"; // e.g., "Pothole", "Flash Flood"

        public SeverityLevel Severity { get; set; } = SeverityLevel.Low;
        public IncidentStatus Status { get; set; } = IncidentStatus.Pending;

        // Location Data for Map Integration
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // High-Scale Tip: Track who reported it (link to Identity later)
        public string? ReporterUserId { get; set; }
    }
}