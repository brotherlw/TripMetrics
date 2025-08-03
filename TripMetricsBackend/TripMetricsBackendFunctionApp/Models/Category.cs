using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class Category
    {
        public int C_Id { get; set; } // Primary Key
        public string Description { get; set; } // Valid type for string data

        [JsonIgnore]
        public ICollection<Achievement> Achievements { get; set; } // Navigation property
    }
}

//first category should be "RecurringAchievements" to save recurring achievements