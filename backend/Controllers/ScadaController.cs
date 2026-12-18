using GeneralAdmin.Backend.DTOs.Scada;
using GeneralAdmin.Backend.Services.Scada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GeneralAdmin.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/scada")]
public class ScadaController : ControllerBase
{
    private readonly IScadaRealtimeService _realtime;
    private readonly IScadaAlarmService _alarm;
    private readonly IScadaHistoryService _history;

    public ScadaController(
        IScadaRealtimeService realtime,
        IScadaAlarmService alarm,
        IScadaHistoryService history)
    {
        _realtime = realtime;
        _alarm = alarm;
        _history = history;
    }

    // ==================== 实时监控 ====================
    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview() => Ok(await _realtime.GetOverviewAsync());

    [HttpGet("points")]
    public async Task<IActionResult> GetPoints() => Ok(await _realtime.GetPointsAsync());

    // ==================== 报警 ====================
    [HttpGet("alarms")]
    public async Task<IActionResult> GetAlarms() => Ok(await _alarm.GetAlarmsAsync());

    [HttpPatch("alarms/{id}/ack")]
    public async Task<IActionResult> AcknowledgeAlarm(int id, [FromBody] ScadaAlarmActionRequest? request)
        => await _alarm.AcknowledgeAlarmAsync(id, request?.User ?? User.Identity?.Name) ? NoContent() : NotFound();

    [HttpPatch("alarms/{id}/clear")]
    public async Task<IActionResult> ClearAlarm(int id, [FromBody] ScadaAlarmActionRequest? request)
        => await _alarm.ClearAlarmAsync(id, request?.User ?? User.Identity?.Name) ? NoContent() : NotFound();

    [HttpDelete("alarms/{id}")]
    public async Task<IActionResult> DeleteAlarm(int id)
        => await _alarm.DeleteAlarmAsync(id) ? NoContent() : NotFound();

    // ==================== 历史曲线 ====================
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int pointId, [FromQuery] int hours = 24)
    {
        if (pointId <= 0) return BadRequest(new { message = "请选择监测点" });
        try
        {
            return Ok(await _history.GetHistoryAsync(pointId, hours));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
