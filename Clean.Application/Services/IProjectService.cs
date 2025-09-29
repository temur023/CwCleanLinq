using Clean.Applicationn.Dtos.Project;

namespace Clean.Applicationn.Services;

public interface IProjectService
{
    Task<List<ProjectGetDto>> GetAll();
    Task<ProjectGetDto?> GetWithMostTasks();
    Task<ProjectGetDto> GetById(int id);
    Task<ProjectGetDto> Add(ProjectCreateDto project);
    Task<ProjectGetDto> Update(ProjectCreateDto project);
    Task<bool> Delete(int id);
}