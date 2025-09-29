using Clean.Applicationn.Dtos.Project;
using Clean.Applicationn.Dtos.TaskAssignment;

namespace Clean.Applicationn.Services;

public interface ITaskAssignmentService
{
    Task<List<TaskAssignmentGetDto>> GetAll();
    Task<TaskAssignmentGetDto> GetById(int id);
    Task<TaskAssignmentGetDto> Add(TaskAssignmentCreateDto taskAssignment);
    Task<TaskAssignmentGetDto> Update(TaskAssignmentCreateDto taskAssignment);
    Task<bool> Delete(int id);
    Task<List<TaskAssignmentGetDto>> GetAssignmentsByUser(int userId);
    Task<List<TaskAssignmentGetDto>> GetAssignmentsByTask(int taskId);
}