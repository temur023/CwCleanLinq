namespace Clean.Applicationn.Dtos.TaskAssignment;

public class TaskAssignmentCreateDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime AssignedDate { get; set; }
}