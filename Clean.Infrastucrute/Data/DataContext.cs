using Clean.Applicationn.Abstractions;
using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace Clean.Infrastructuree.Data;

public class DataContext:DbContext,IDbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<TaskAssignment> TaskAssignments { get; set; }
    public DbSet<Clean.Domainnn.Entities.Task> Tasks { get; set; }
    public DbSet<Project> Projects { get; set; }

    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
    }
}