using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    public class Friendship
    {
        public string User1_Id { get; set; }

        [JsonIgnore]
        public User User1 { get; set; }

        public string User2_Id { get; set; }

        [JsonIgnore]
        public User User2 { get; set; }

        public DateTime CreatedAt { get; set; }
        public string InitiatorId { get; set; }
    }
}