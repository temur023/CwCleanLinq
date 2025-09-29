using Clean.Applicationn.Abstractions;
using Clean.Applicationn.Dtos.TaskAssignment;
using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clean.Applicationn.Services;

public class TaskAssignService(IDbContext context):ITaskAssignmentService
{
    public async Task<List<TaskAssignmentGetDto>> GetAll()
    {
        var tasks = await context.TaskAssignments.Select(t => new TaskAssignmentGetDto()
        {
            Id = t.Id,
            TaskId = t.TaskId,
            AssignedDate = t.AssignedDate,
            UserId = t.UserId
        }).ToListAsync();
        return tasks;
    }

    public async Task<TaskAssignmentGetDto> GetById(int id)
    {
        var exist = await context.TaskAssignments.FindAsync(id);
        if (exist == null) throw new Exception("No task assignment found!");
        return new TaskAssignmentGetDto()
        {
            Id = exist.Id,
            TaskId = exist.TaskId,
            AssignedDate = exist.AssignedDate,
            UserId = exist.UserId
        };
    }

    public async Task<TaskAssignmentGetDto> Add(TaskAssignmentCreateDto taskAssignment)
    {
        var taskexist = await context.Tasks.FindAsync(taskAssignment.TaskId);
        if (taskexist == null) throw new Exception("No task Found!");
        var userexist = await context.Users.FindAsync(taskAssignment.UserId);
        if (userexist == null) throw new Exception("No user Found!");
        var model = new TaskAssignment()
        {
            TaskId = taskAssignment.TaskId,
            UserId = taskAssignment.UserId,
            AssignedDate = taskAssignment.AssignedDate
        };
        await context.TaskAssignments.AddAsync(model);
        await context.SaveChangesAsync();
        return new TaskAssignmentGetDto()
        {
            Id = model.Id,
            TaskId = model.TaskId,
            UserId = model.UserId,
            AssignedDate = model.AssignedDate
        };
    }

    public async Task<TaskAssignmentGetDto> Update(TaskAssignmentCreateDto taskAssignment)
    {
        var exist = await context.TaskAssignments.FindAsync(taskAssignment.Id);
        if (exist == null) throw new Exception("No task found!");
        var taskexist = await context.Tasks.FindAsync(taskAssignment.TaskId);
        if (taskexist == null) throw new Exception("No task Found!");
        var userexist = await context.Users.FindAsync(taskAssignment.UserId);
        if (userexist == null) throw new Exception("No user Found!");
        exist.AssignedDate = taskAssignment.AssignedDate;
        exist.TaskId = taskAssignment.TaskId;
        exist.UserId = taskAssignment.UserId;
        await context.SaveChangesAsync();
        return new TaskAssignmentGetDto()
        {
            Id = exist.Id,
            UserId = taskAssignment.UserId,
            TaskId = taskAssignment.TaskId,
            AssignedDate = taskAssignment.AssignedDate
        };
    }

    public async Task<bool> Delete(int id)
    {
        var exist = await context.TaskAssignments.FindAsync(id);
        if (exist == null) throw new Exception("No task assignment found!");
        context.TaskAssignments.Remove(exist);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<TaskAssignmentGetDto>> GetAssignmentsByUser(int userId)
    {
        var exist = await context.Users.FindAsync(userId);
        if (exist == null) throw new Exception("No user found!");
        var query = await (from t in context.TaskAssignments
            where t.UserId == userId
            select new TaskAssignmentGetDto()
            {
                Id = t.Id,
                UserId = t.UserId,
                AssignedDate = t.AssignedDate,
                TaskId = t.TaskId
            }).ToListAsync();
        return query;
    }

    public async Task<List<TaskAssignmentGetDto>> GetAssignmentsByTask(int taskId)
    {
        var exist = await context.Tasks.FindAsync(taskId);
        if (exist == null) throw new Exception("No task found!");
        var query = await (from t in context.TaskAssignments
            where t.TaskId == taskId
            select new TaskAssignmentGetDto()
            {
                Id = t.Id,
                TaskId = t.TaskId,
                UserId = t.UserId,
                AssignedDate = t.AssignedDate
            }).ToListAsync();
        return query;
    }
}