using App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("monitoring")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSystemMonitoring()
        {
            var monitoringData = await _adminService.GetSystemMonitoringAsync();
            return Ok(monitoringData);
        }

        [HttpPost("kill-task/{taskId:guid}")]
        public async Task<IActionResult> KillTask(Guid taskId)
        {
            bool killed = await _adminService.KillTaskAsync(taskId);
            if (!killed)
                return NotFound(new { message = "Задачу не знайдено." });

            return Ok(new { message = $"Задачу {taskId} успішно зупинено адміністратором." });
        }

        [AllowAnonymous]
        [HttpGet("autoscale-status")]
        public async Task<IActionResult> GetAutoscaleStatus([FromQuery] int? activeContainers)
        {
            var status = await _adminService.GetAutoscaleStatusAsync(activeContainers);
            return Ok(status);
        }
    }
}