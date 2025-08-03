using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class UserAchievement
    {
        public string U_Id { get; set; } // Part of Composite Key

        [JsonIgnore]
        public User User { get; set; } // Navigation property

        public int A_Id { get; set; } // Part of Composite Key

        [JsonIgnore]
        public Achievement Achievement { get; set; } // Navigation property

        public double AchievementPercentage { get; set; } // Valid type for numeric data

        public bool IsDone { get; set; } // True if achievement is completed

        public bool IsLocked { get; set; } // True if achievement is locked (cannot be updated)
    }
}