using System;

namespace Clean.Domainnn.Entities;

// - Id (int)
//     - TaskId (int) [Foreign Key]
//     - UserId (int) [Foreign Key]
//     - AssignedDate (DateTime)
public class TaskAssignment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime AssignedDate { get; set; }
}