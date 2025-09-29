using Clean.Applicationn.Abstractions;
using Clean.Applicationn.Dtos.Task;
using Microsoft.EntityFrameworkCore;
using Task = Clean.Domainnn.Entities.Task;

namespace Clean.Applicationn.Services;

public class TaskService(IDbContext context):ITaskService
{
    public async Task<List<TaskGetDto>> GetAll()
    {
        var tasks = await context.Tasks.Select(t => new TaskGetDto()
        {
            Id = t.Id,
            CreatedUserId = t.CreatedUserId,
            Title = t.Title,
            Description = t.Description,
            ProjectId = t.ProjectId,
            DueDate = t.DueDate
        }).ToListAsync();
        return tasks;
    }

    public async Task<TaskGetDto> GetById(int id)
    {
        var exist = await context.Tasks.FindAsync(id);
        if (exist == null) throw new Exception("No task found!");
        return new TaskGetDto()
        {
            Id = exist.Id,
            CreatedUserId = exist.CreatedUserId,
            Description = exist.Description,
            ProjectId = exist.ProjectId,
            DueDate = exist.DueDate,
            Title = exist.Title
        };
    }

    public async Task<List<TaskGetDto>> GetByProjectId(int projectId)
    {
        var exist = await context.Projects.FindAsync(projectId);
        if (exist == null) throw new Exception("No project found!");
        var byproj = await (from t in context.Tasks
            where t.ProjectId == projectId
            select new TaskGetDto()
            {
                Id = t.Id,
                CreatedUserId = t.CreatedUserId,
                Description = t.Description,
                ProjectId = t.ProjectId,
                DueDate = t.DueDate,
                Title = t.Title
            }).ToListAsync();
        return byproj;
    }

    public async Task<List<TaskGetDto>> GetByUserId(int userId)
    {
        var exist = await context.Users.FindAsync(userId);
        if (exist == null) throw new Exception("No user found!");
        var byuser = await (from t in context.Tasks
            where t.CreatedUserId == userId
            select new TaskGetDto()
            {
                Id = t.Id,
                CreatedUserId = t.CreatedUserId,
                Description = t.Description,
                ProjectId = t.ProjectId,
                DueDate = t.DueDate,
                Title = t.Title
            }).ToListAsync();
        return byuser;
    }

    public async Task<List<TaskGetDto>> GetTasksDueSoon(int days)
    {
        var now = DateTime.Now;
        var due = now.AddDays(days);
        var query = await (from t in context.Tasks where t.DueDate>=now && t.DueDate<=due
            select new TaskGetDto()
            {
                Id = t.Id,
                CreatedUserId = t.CreatedUserId,
                Description = t.Description,
                ProjectId = t.ProjectId,
                DueDate = t.DueDate,
                Title = t.Title
            }).ToListAsync();
        return query;
    }
    public async Task<TaskGetDto> Add(TaskCreateDto task)
    {
        var projexist = await context.Projects.FindAsync(task.ProjectId);
        if (projexist == null) throw new Exception("No project Found!");
        var userexist = await context.Users.FindAsync(task.CreatedUserId);
        if (userexist == null) throw new Exception("No user Found!");
        var model = new Task()
        {
           Title = task.Title,
           Description = task.Description,
           CreatedUserId = task.CreatedUserId,
           ProjectId = task.ProjectId,
           DueDate = task.DueDate,
        };
        await context.Tasks.AddAsync(model);
        await context.SaveChangesAsync();
        return new TaskGetDto()
        {
            Id = model.Id,
            Title = task.Title,
            Description = task.Description,
            CreatedUserId = task.CreatedUserId,
            ProjectId = task.ProjectId,
            DueDate = task.DueDate
        };
    }

    public async Task<TaskGetDto> Update(TaskCreateDto task)
    {
        var exist = await context.Tasks.FindAsync(task.Id);
        if (exist == null) throw new Exception("No task found!");
        var projexist = await context.Projects.FindAsync(task.ProjectId);
        if (projexist == null) throw new Exception("No project Found!");
        var userexist = await context.Users.FindAsync(task.CreatedUserId);
        if (projexist == null) throw new Exception("No user Found!");
        exist.Title = task.Title;
        exist.Description = task.Description;
        exist.CreatedUserId = task.CreatedUserId;
        exist.DueDate = task.DueDate;
        exist.ProjectId = task.ProjectId;
        await context.SaveChangesAsync();
        return new TaskGetDto()
        {
            Id = exist.Id,
            Description = task.Description,
            CreatedUserId = task.CreatedUserId,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId
        };
    }

    public async Task<bool> Delete(int id)
    {
        var exist = await context.Tasks.FindAsync(id);
        if (exist == null) throw new Exception("No task found!");
        context.Tasks.Remove(exist);
        await context.SaveChangesAsync();
        return true;
    }
}