namespace TripMetricsBackendFunctionApp.Models
{
    public class DriverStatistics
    {
        public string U_Id { get; set; } // User Id
        public User User { get; set; }

        // Aggregated trip statistics
        public int TotalTrips { get; set; }
        public double TotalDistanceKm { get; set; }
        public double AverageDistancePerTripKm { get; set; }
        public double TotalDrivingHours { get; set; }
        public double AverageSpeedKmH { get; set; }
        public double TopSpeedKmH { get; set; }
        public DateTime? FirstTripDate { get; set; }
        public DateTime? LastTripDate { get; set; }
        public int TotalAchievements { get; set; }
    }
}
