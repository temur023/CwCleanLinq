using Clean.Applicationn.Dtos.User;

namespace Clean.Applicationn.Services;

public interface IUserService
{
    Task<List<UserGetDto>> GetAll();
    Task<UserGetDto> GetUsersWithMostTasks();
    Task<UserGetDto> GetById(int id);
    Task<UserGetDto> Add(UserCreateDto user);
    Task<UserGetDto> Update(UserCreateDto user);
    Task<bool> Delete(int id);
}