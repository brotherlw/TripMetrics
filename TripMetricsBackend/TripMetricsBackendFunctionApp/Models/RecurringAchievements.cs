using System;
using System.Text.Json.Serialization;

namespace TripMetricsBackendFunctionApp.Models
{
    /// Template for achievements that should be created automatically on a recurring schedule.
    public class RecurringAchievement
    {
        public int RA_Id { get; set; } // Primary Key
        public int Achievement_Id { get; set; } // Foreign Key to Achievement

        [JsonIgnore]
        public Achievement Achievement { get; set; } // Navigation property

        /// The date when the recurring achievement schedule starts.
        public DateOnly StartDate { get; set; }

        /// The date when the recurring achievement schedule ends.
        public DateOnly EndDate { get; set; }

        /// How often the achievement should be created.
        public RecurrenceType Recurrence { get; set; }
        public DateOnly NextOccurrence { get; set; }
    }

    public enum RecurrenceType
    {
        Daily = 1,
        Weekly = 2,
        Monthly = 3,
        Yearly = 4
    }
}