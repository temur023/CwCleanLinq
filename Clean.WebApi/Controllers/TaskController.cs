using Clean.Applicationn.Dtos.Task;
using Clean.Applicationn.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanLinq.Controllers;
[ApiController]
[Route("[controller]")]
public class TaskController(ITaskService service):Controller
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("GetTasksByProject")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        return Ok(await service.GetByProjectId(projectId));
    }

    [HttpGet("GetTasksByUser")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        return Ok(await service.GetByUserId(userId));
    }

    [HttpGet("GetTasksDueSoon")]
    public async Task<IActionResult> GetDueSoon(int days)
    {
        return Ok(await service.GetTasksDueSoon(days));
    }
    [HttpGet("Get-by-id")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await service.GetById(id));
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add(TaskCreateDto task)
    {
        return Ok(await service.Add(task));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update(TaskCreateDto task)
    {
        return Ok(await service.Update(task));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await service.Delete(id));
    }
}