using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task = Clean.Domainnn.Entities.Task;

namespace Clean.Infrastructuree.Configuration;

public class TaskConfiguration:IEntityTypeConfiguration<Clean.Domainnn.Entities.Task>
{

    public void Configure(EntityTypeBuilder<Task> builder)
    {
        builder.Property(t => t.Title).HasMaxLength(60);
        builder.Property(t => t.Description).HasMaxLength(255);
    }
}