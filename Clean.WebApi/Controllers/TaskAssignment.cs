using Clean.Applicationn.Dtos.TaskAssignment;
using Clean.Applicationn.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanLinq.Controllers;
[ApiController]
[Route("[controller]")]
public class TaskAssignmentController(ITaskAssignmentService service):Controller
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("GetAssignmentsByUser")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        return Ok(await service.GetAssignmentsByUser(userId));
    }

    [HttpGet("GetAssignmentsByTask")]
    public async Task<IActionResult> GetByTask(int taskId)
    {
        return Ok(await service.GetAssignmentsByTask(taskId));
    }
    
    [HttpGet("Get-by-id")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await service.GetById(id));
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add(TaskAssignmentCreateDto task)
    {
        return Ok(await service.Add(task));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update(TaskAssignmentCreateDto task)
    {
        return Ok(await service.Update(task));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await service.Delete(id));
    }
}