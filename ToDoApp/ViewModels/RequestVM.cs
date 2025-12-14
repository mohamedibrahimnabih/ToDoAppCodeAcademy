namespace ToDoApp.ViewModels
{
    public record RequestVM(string title, string description, DateTime deadLine, int userId, List<IFormFile> files);
}
