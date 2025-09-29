using Clean.Applicationn.Dtos.Project;
using Clean.Applicationn.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanLinq.Controllers;
[ApiController]
[Route("[controller]")]
public class Projectontroller(IProjectService service):Controller
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("GetProjectsWithMostTasks")]
    public async Task<IActionResult> GetMost()
    {
        return Ok(await service.GetWithMostTasks());
    }
    [HttpGet("Get-by-id")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await service.GetById(id));
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add(ProjectCreateDto project)
    {
        return Ok(await service.Add(project));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update(ProjectCreateDto project)
    {
        return Ok(await service.Update(project));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await service.Delete(id));
    }
}