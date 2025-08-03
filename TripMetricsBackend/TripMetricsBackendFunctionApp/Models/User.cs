using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class User
    {
        public string U_Id { get; set; } // Primary Key, string (1-128)
        public string Name { get; set; }
        public bool IsOnline { get; set; } // "true" or "false"

        [JsonIgnore]
        public ICollection<DriverLogbook> DriverLogbooks { get; set; } // Navigation property

        [JsonIgnore]
        public ICollection<UserAchievement> UserAchievements { get; set; } // Navigation property

        [JsonIgnore]
        public ICollection<Friendship> FriendshipsAsUser1 { get; set; } // Navigation property

        [JsonIgnore]
        public ICollection<Friendship> FriendshipsAsUser2 { get; set; } // Navigation property
    }
}