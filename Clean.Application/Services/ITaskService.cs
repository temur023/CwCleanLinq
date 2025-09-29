using Clean.Applicationn.Dtos.Task;

namespace Clean.Applicationn.Services;

public interface ITaskService
{
    Task<List<TaskGetDto>> GetAll();
    Task<List<TaskGetDto>> GetByProjectId(int projectId);
    Task<List<TaskGetDto>> GetByUserId(int userId);
    Task<List<TaskGetDto>> GetTasksDueSoon(int days);
    Task<TaskGetDto> GetById(int id);
    Task<TaskGetDto> Add(TaskCreateDto task);
    Task<TaskGetDto> Update(TaskCreateDto task);
    Task<bool> Delete(int id);
}