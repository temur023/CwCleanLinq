namespace Clean.Applicationn.Dtos.Task;

public class TaskCreateDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public int ProjectId { get; set; }
    public int CreatedUserId { get; set; }
}