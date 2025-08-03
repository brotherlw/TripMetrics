using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class DriverLogbook
    {
        public int DL_Id { get; set; }
        public string U_Id { get; set; }

        [JsonIgnore]
        public User User { get; set; }
        public double DistanceKm { get; set; }
        public DateTime Start_Date_Time { get; set; }
        public DateTime End_Date_Time { get; set; }
        public double TopSpeedKmH { get; set; }

        [JsonIgnore]
        public ICollection<GPSPosition> GPSPositions { get; set; }
    }
}