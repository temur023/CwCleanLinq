using Clean.Applicationn.Abstractions;
using Clean.Applicationn.Dtos.Project;
using Clean.Applicationn.Dtos.User;
using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clean.Applicationn.Services;

public class ProjectService(IDbContext context):IProjectService
{
    public async Task<List<ProjectGetDto>> GetAll()
    {
        var projects = await context.Projects.Select(u => new ProjectGetDto()
        {
            Id = u.Id,
            Name = u.Name,
            Description = u.Description,
            EndDate = u.EndDate,
            StartDate = u.StartDate
        }).ToListAsync();
        return projects;
    }

    public async Task<ProjectGetDto> GetById(int id)
    {
        var exist = await context.Projects.FindAsync(id);
        if (exist == null) throw new Exception("No project found!");
        return new ProjectGetDto()
        {
            Id = exist.Id,
            Name = exist.Name,
            Description = exist.Description,
            EndDate = exist.EndDate,
            StartDate = exist.StartDate
        };
    }

    public async Task<ProjectGetDto?> GetWithMostTasks()
    {
        var query = await ( from p in context.Projects
            join t in context.Tasks on p.Id equals t.ProjectId into taskGroup
            orderby taskGroup.Count() descending
            select new ProjectGetDto()
            {
                Id = p.Id,
                Description = p.Description,
                Name = p.Name,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                TaskCount = taskGroup.Count()
            }).FirstOrDefaultAsync();
        return query;
    }
    public async Task<ProjectGetDto> Add(ProjectCreateDto project)
    {
        var model = new Project()
        {
            Name = project.Name,
            Description = project.Description,
            EndDate = project.EndDate,
            StartDate = project.StartDate
        };
        await context.Projects.AddAsync(model);
        await context.SaveChangesAsync();
        return new ProjectGetDto()
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            EndDate = model.EndDate,
            StartDate = model.StartDate
        };
    }

    public async Task<ProjectGetDto> Update(ProjectCreateDto project)
    {
        var exist = await context.Projects.FindAsync(project.Id);
        if (exist == null) throw new Exception("No project found!");
        exist.Name = project.Name;
        exist.Description = project.Description;
        exist.StartDate = project.StartDate;
        exist.EndDate = project.EndDate;
        await context.SaveChangesAsync();
        return new ProjectGetDto()
        {
            Id = exist.Id,
            Name = project.Name,
            Description = project.Description,
            StartDate = project.StartDate,
            EndDate = project.EndDate
        };
    }

    public async Task<bool> Delete(int id)
    {
        var exist = await context.Projects.FindAsync(id);
        if (exist == null) throw new Exception("No project found!");
        context.Projects.Remove(exist);
        await context.SaveChangesAsync();
        return true;
    }
}