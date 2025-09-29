using Clean.Applicationn.Abstractions;
using Clean.Applicationn.Dtos.User;
using Clean.Domainnn.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clean.Applicationn.Services;

public class UserService(IDbContext context):IUserService
{
    public async Task<List<UserGetDto>> GetAll()
    {
        var users = await context.Users.Select(u => new UserGetDto()
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            RegistrationDate = u.RegistrationDate
        }).ToListAsync();
        return users;
    }

    public async Task<UserGetDto?> GetUsersWithMostTasks()
    {
        var query = await (from u in context.Users
            join t in context.TaskAssignments on u.Id equals t.UserId into usertask
            orderby usertask.Count() descending
            select new UserGetDto()
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                RegistrationDate = u.RegistrationDate,
                TaskCount = usertask.Count()
            }).FirstOrDefaultAsync();
        return query;
    }

    public async Task<UserGetDto> GetById(int id)
    {
        var exist = await context.Users.FindAsync(id);
        if (exist == null) throw new Exception("No user found!");
        return new UserGetDto()
        {
            Id = exist.Id,
            Name = exist.Name,
            Email = exist.Email,
            RegistrationDate = exist.RegistrationDate
        };
    }

    public async Task<UserGetDto> Add(UserCreateDto user)
    {
        var model = new User()
        {
            Email = user.Email,
            Name = user.Name,
            RegistrationDate = user.RegistrationDate
        };
        await context.Users.AddAsync(model);
        await context.SaveChangesAsync();
        return new UserGetDto()
        {
            Id = model.Id,
            Email = user.Email,
            Name = user.Name,
            RegistrationDate = user.RegistrationDate
        };
    }

    public async Task<UserGetDto> Update(UserCreateDto user)
    {
        var exist = await context.Users.FindAsync(user.Id);
        if (exist == null) throw new Exception("No user found!");
        exist.Email = user.Email;
        exist.Name = user.Name;
        exist.RegistrationDate = user.RegistrationDate;
        await context.SaveChangesAsync();
        return new UserGetDto()
        {
            Id = exist.Id,
            Email = user.Name,
            Name = user.Name,
            RegistrationDate = user.RegistrationDate
        };
    }

    public async Task<bool> Delete(int id)
    {
        var exist = await context.Users.FindAsync(id);
        if (exist == null) throw new Exception("No user found!");
        context.Users.Remove(exist);
        await context.SaveChangesAsync();
        return true;
    }
}