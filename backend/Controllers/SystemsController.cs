using GeneralAdmin.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GeneralAdmin.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SystemsController : ControllerBase
{
    private readonly ISystemService _systemService;

    public SystemsController(ISystemService systemService) => _systemService = systemService;

    /// <summary>当前登录用户可访问的子系统</summary>
    [HttpGet("my")]
    public async Task<IActionResult> GetMySystems()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue("sub");
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "无法识别当前用户" });

        return Ok(await _systemService.GetMySystemsAsync(userId));
    }
}
