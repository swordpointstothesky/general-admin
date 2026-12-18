using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Services.Mes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GeneralAdmin.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/mes")]
public class MesController : ControllerBase
{
    private readonly IMesWorkOrderService _workOrder;
    private readonly IMesEquipmentService _equipment;
    private readonly IMesQualityService _quality;
    private readonly IMesProcessService _process;
    private readonly IMesReportService _report;
    private readonly IMesScheduleService _schedule;
    private readonly IMesCheckService _check;
    private readonly IMesDashboardService _dashboard;

    public MesController(
        IMesWorkOrderService workOrder,
        IMesEquipmentService equipment,
        IMesQualityService quality,
        IMesProcessService process,
        IMesReportService report,
        IMesScheduleService schedule,
        IMesCheckService check,
        IMesDashboardService dashboard)
    {
        _workOrder = workOrder;
        _equipment = equipment;
        _quality = quality;
        _process = process;
        _report = report;
        _schedule = schedule;
        _check = check;
        _dashboard = dashboard;
    }

    // ==================== 生产工单 ====================
    [HttpGet("work-orders")]
    public async Task<IActionResult> GetWorkOrders() => Ok(await _workOrder.GetWorkOrdersAsync());

    [HttpPost("work-orders")]
    public async Task<IActionResult> CreateWorkOrder([FromBody] MesWorkOrderRequest request)
        => Ok(await _workOrder.CreateWorkOrderAsync(request));

    [HttpPut("work-orders/{id}")]
    public async Task<IActionResult> UpdateWorkOrder(int id, [FromBody] MesWorkOrderRequest request)
        => await _workOrder.UpdateWorkOrderAsync(id, request) ? NoContent() : NotFound();

    [HttpPatch("work-orders/{id}/status")]
    public async Task<IActionResult> ChangeWorkOrderStatus(int id, [FromBody] MesChangeStatusRequest request)
        => await _workOrder.ChangeWorkOrderStatusAsync(id, request.Status) ? NoContent() : NotFound();

    [HttpDelete("work-orders/{id}")]
    public async Task<IActionResult> DeleteWorkOrder(int id)
        => await _workOrder.DeleteWorkOrderAsync(id) ? NoContent() : NotFound();

    // ==================== 设备 ====================
    [HttpGet("equipment")]
    public async Task<IActionResult> GetEquipments() => Ok(await _equipment.GetEquipmentsAsync());

    [HttpPost("equipment")]
    public async Task<IActionResult> CreateEquipment([FromBody] MesEquipmentRequest request)
        => Ok(await _equipment.CreateEquipmentAsync(request));

    [HttpPut("equipment/{id}")]
    public async Task<IActionResult> UpdateEquipment(int id, [FromBody] MesEquipmentRequest request)
        => await _equipment.UpdateEquipmentAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("equipment/{id}")]
    public async Task<IActionResult> DeleteEquipment(int id)
        => await _equipment.DeleteEquipmentAsync(id) ? NoContent() : NotFound();

    // ==================== 质量追溯 ====================
    [HttpGet("quality-records")]
    public async Task<IActionResult> GetQualityRecords() => Ok(await _quality.GetQualityRecordsAsync());

    [HttpPost("quality-records")]
    public async Task<IActionResult> CreateQualityRecord([FromBody] MesQualityRecordRequest request)
        => Ok(await _quality.CreateQualityRecordAsync(request));

    [HttpPut("quality-records/{id}")]
    public async Task<IActionResult> UpdateQualityRecord(int id, [FromBody] MesQualityRecordRequest request)
        => await _quality.UpdateQualityRecordAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("quality-records/{id}")]
    public async Task<IActionResult> DeleteQualityRecord(int id)
        => await _quality.DeleteQualityRecordAsync(id) ? NoContent() : NotFound();

    // ==================== 工序定义 ====================
    [HttpGet("processes")]
    public async Task<IActionResult> GetProcesses() => Ok(await _process.GetProcessesAsync());

    [HttpPost("processes")]
    public async Task<IActionResult> CreateProcess([FromBody] MesProcessRequest request)
        => Ok(await _process.CreateProcessAsync(request));

    [HttpPut("processes/{id}")]
    public async Task<IActionResult> UpdateProcess(int id, [FromBody] MesProcessRequest request)
        => await _process.UpdateProcessAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("processes/{id}")]
    public async Task<IActionResult> DeleteProcess(int id)
        => await _process.DeleteProcessAsync(id) ? NoContent() : NotFound();

    // ==================== 工单工序 ====================
    [HttpGet("work-order-processes")]
    public async Task<IActionResult> GetWorkOrderProcesses() => Ok(await _process.GetWorkOrderProcessesAsync());

    [HttpPost("work-order-processes")]
    public async Task<IActionResult> CreateWorkOrderProcess([FromBody] MesWorkOrderProcessRequest request)
    {
        try { return Ok(await _process.CreateWorkOrderProcessAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("work-order-processes/{id}")]
    public async Task<IActionResult> UpdateWorkOrderProcess(int id, [FromBody] MesWorkOrderProcessRequest request)
    {
        try { return await _process.UpdateWorkOrderProcessAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("work-order-processes/{id}")]
    public async Task<IActionResult> DeleteWorkOrderProcess(int id)
        => await _process.DeleteWorkOrderProcessAsync(id) ? NoContent() : NotFound();

    // ==================== 报工记录 ====================
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports() => Ok(await _report.GetReportsAsync());

    [HttpPost("reports")]
    public async Task<IActionResult> CreateReport([FromBody] MesReportRequest request)
    {
        try { return Ok(await _report.CreateReportAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("reports/{id}")]
    public async Task<IActionResult> UpdateReport(int id, [FromBody] MesReportRequest request)
    {
        try { return await _report.UpdateReportAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("reports/{id}")]
    public async Task<IActionResult> DeleteReport(int id)
        => await _report.DeleteReportAsync(id) ? NoContent() : NotFound();

    // ==================== 生产排产 ====================
    [HttpGet("schedules")]
    public async Task<IActionResult> GetSchedules() => Ok(await _schedule.GetSchedulesAsync());

    [HttpPost("schedules")]
    public async Task<IActionResult> CreateSchedule([FromBody] MesScheduleRequest request)
    {
        try { return Ok(await _schedule.CreateScheduleAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("schedules/{id}")]
    public async Task<IActionResult> UpdateSchedule(int id, [FromBody] MesScheduleRequest request)
    {
        try { return await _schedule.UpdateScheduleAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("schedules/{id}")]
    public async Task<IActionResult> DeleteSchedule(int id)
        => await _schedule.DeleteScheduleAsync(id) ? NoContent() : NotFound();

    // ==================== 点检项目 ====================
    [HttpGet("check-items")]
    public async Task<IActionResult> GetCheckItems() => Ok(await _check.GetCheckItemsAsync());

    [HttpPost("check-items")]
    public async Task<IActionResult> CreateCheckItem([FromBody] MesCheckItemRequest request)
    {
        try { return Ok(await _check.CreateCheckItemAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("check-items/{id}")]
    public async Task<IActionResult> UpdateCheckItem(int id, [FromBody] MesCheckItemRequest request)
    {
        try { return await _check.UpdateCheckItemAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("check-items/{id}")]
    public async Task<IActionResult> DeleteCheckItem(int id)
        => await _check.DeleteCheckItemAsync(id) ? NoContent() : NotFound();

    // ==================== 点检记录 ====================
    [HttpGet("check-records")]
    public async Task<IActionResult> GetCheckRecords() => Ok(await _check.GetCheckRecordsAsync());

    [HttpPost("check-records")]
    public async Task<IActionResult> CreateCheckRecord([FromBody] MesCheckRecordRequest request)
    {
        try { return Ok(await _check.CreateCheckRecordAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("check-records/{id}")]
    public async Task<IActionResult> UpdateCheckRecord(int id, [FromBody] MesCheckRecordRequest request)
    {
        try { return await _check.UpdateCheckRecordAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("check-records/{id}")]
    public async Task<IActionResult> DeleteCheckRecord(int id)
        => await _check.DeleteCheckRecordAsync(id) ? NoContent() : NotFound();

    // ==================== 保养计划 ====================
    [HttpGet("maintenance-plans")]
    public async Task<IActionResult> GetMaintenancePlans() => Ok(await _check.GetMaintenancePlansAsync());

    [HttpPost("maintenance-plans")]
    public async Task<IActionResult> CreateMaintenancePlan([FromBody] MesMaintenancePlanRequest request)
    {
        try { return Ok(await _check.CreateMaintenancePlanAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("maintenance-plans/{id}")]
    public async Task<IActionResult> UpdateMaintenancePlan(int id, [FromBody] MesMaintenancePlanRequest request)
    {
        try { return await _check.UpdateMaintenancePlanAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("maintenance-plans/{id}/complete")]
    public async Task<IActionResult> CompleteMaintenance(int id)
        => await _check.CompleteMaintenanceAsync(id) ? NoContent() : NotFound();

    [HttpDelete("maintenance-plans/{id}")]
    public async Task<IActionResult> DeleteMaintenancePlan(int id)
        => await _check.DeleteMaintenancePlanAsync(id) ? NoContent() : NotFound();

    // ==================== 生产看板 ====================
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard() => Ok(await _dashboard.GetDashboardAsync());
}

public class MesChangeStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
