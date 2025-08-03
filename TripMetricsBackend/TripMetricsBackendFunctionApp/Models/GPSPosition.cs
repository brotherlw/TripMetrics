using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class GPSPosition
    {
        public int G_Id { get; set; } // Primary Key
        public int DL_Id { get; set; } // Foreign Key

        [JsonIgnore]
        public DriverLogbook DriverLogbook { get; set; } // Navigation property

        public DateTime Date_Time { get; set; } // Valid type for date and time // auf milisekunden runeter
        public string GPS_Coordinates { get; set; } // Valid type for string data
    }
}