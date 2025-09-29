using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace Clean.Applicationn.Abstractions;

public interface IDbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<TaskAssignment> TaskAssignments { get; set; }
    public DbSet<Domainnn.Entities.Task> Tasks { get; set; }
    public DbSet<Project> Projects { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}