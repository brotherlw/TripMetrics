using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class Achievement
    {
        public int A_Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateOnly AchievementStartDate { get; set; }
        public DateOnly AchievementExpirationDate { get; set; }
        public int RequiredTripCount { get; set; }
        public int RequiredConsecutiveDays { get; set; }
        public int RequiredDistanceKm { get; set; }
        public TimeOnly RequiredDriveDuration { get; set; }
        public TimeOnly Daytime_ToDriveIn_Start { get; set; }
        public TimeOnly Daytime_ToDriveIn_End { get; set; }
        public double RequiredTopSpeedKmH { get; set; }
        public double RequiredAverageSpeedKmH { get; set; }
        public RequiredTimeOfDay RequiredTimeOfDay { get; set; }
        public int Category_Id { get; set; }

        [JsonIgnore]
        public Category Category { get; set; }

        [JsonIgnore]
        public ICollection<UserAchievement> UserAchievements { get; set; }
    }
    public enum RequiredTimeOfDay
    {
        None = 0,
        Morning,
        Afternoon,
        Evening,
        Night
    }
}
