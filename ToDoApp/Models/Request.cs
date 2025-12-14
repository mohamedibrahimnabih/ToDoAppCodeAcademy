namespace ToDoApp.Models
{
    public enum RequestStatus
    {
        InProcessing,
        Completed,
        Passed,
        Canceled
    }

    public class Request
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime PublishAt { get; set; } = DateTime.Now;
        public DateTime DeadLine { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.InProcessing;
        public bool IsDeleted { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = default!;
    }
}
