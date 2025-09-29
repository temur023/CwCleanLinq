using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using Microsoft.VisualBasic.CompilerServices;

namespace Clean.Domainnn.Entities;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public Project Project { get; set; }
    public int ProjectId { get; set; }
    public User CreatedUser { get; set; }
    public int CreatedUserId { get; set; }
    public ICollection<TaskAssignment> TaskAssignments { get; set; }
}