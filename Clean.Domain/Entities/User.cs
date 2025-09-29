using System;
using System.Collections.Generic;

namespace Clean.Domainnn.Entities;
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTime RegistrationDate { get; set; }

    public ICollection<Task> Tasks { get; set; }
    public ICollection<TaskAssignment> TaskAssignments { get; set; }
}