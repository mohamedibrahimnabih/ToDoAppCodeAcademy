namespace ToDoApp.Models
{
    public class RequestFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int RequestId { get; set; }
        public Request Request { get; set; } = default!;
    }
}
