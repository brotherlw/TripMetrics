namespace TripMetricsBackendFunctionApp.Models
{
    public enum FriendshipRequestStatus
    {
        Pending,
        Accepted,
        Denied
    }

    public class FriendshipRequest
    {
        public int Id { get; set; }
        public string RequesterId { get; set; }
        public string ReceiverId { get; set; }
        public FriendshipRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}