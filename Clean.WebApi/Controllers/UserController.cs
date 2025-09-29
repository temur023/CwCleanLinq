using Clean.Applicationn.Dtos.User;
using Clean.Applicationn.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanLinq.Controllers;
[ApiController]
[Route("[controller]")]
public class UserController(IUserService service):Controller
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("GetUsersWithMostTasks")]
    public async Task<IActionResult> GetMost()
    {
        return Ok(await service.GetUsersWithMostTasks());
    }
    
    [HttpGet("Get-by-id")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await service.GetById(id));
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add(UserCreateDto user)
    {
        return Ok(await service.Add(user));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update(UserCreateDto user)
    {
        return Ok(await service.Update(user));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await service.Delete(id));
    }
}