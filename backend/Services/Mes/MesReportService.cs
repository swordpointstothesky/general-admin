using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesReportService : IMesReportService
{
    private readonly AppDbContext _context;

    public MesReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MesReportDto>> GetReportsAsync()
    {
        return await _context.MesReports
            .OrderByDescending(x => x.Id)
            .Select(x => new MesReportDto
            {
                Id = x.Id,
                WorkOrderId = x.WorkOrderId,
                WorkOrderNo = x.WorkOrderNo,
                ProductName = x.ProductName,
                ProcessName = x.ProcessName,
                Quantity = x.Quantity,
                Operator = x.Operator,
                ReportTime = x.ReportTime,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesReportDto> CreateReportAsync(MesReportRequest request)
    {
        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");

        using var tx = await _context.Database.BeginTransactionAsync();

        var entity = new MesReport
        {
            WorkOrderId = workOrder.Id,
            WorkOrderNo = workOrder.OrderNo,
            ProductName = workOrder.ProductName,
            ProcessName = request.ProcessName.Trim(),
            Quantity = request.Quantity,
            Operator = request.Operator,
            ReportTime = request.ReportTime ?? DateTime.Now,
            Remark = request.Remark,
        };
        _context.MesReports.Add(entity);
        await _context.SaveChangesAsync();

        await ApplyReportProgressAsync(workOrder.Id, entity.ProcessName, entity.Quantity);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return ToDto(entity);
    }

    public async Task<bool> UpdateReportAsync(int id, MesReportRequest request)
    {
        var entity = await _context.MesReports.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");

        using var tx = await _context.Database.BeginTransactionAsync();

        var oldWorkOrderId = entity.WorkOrderId;
        var oldProcessName = entity.ProcessName;
        var oldQuantity = entity.Quantity;

        entity.WorkOrderId = workOrder.Id;
        entity.WorkOrderNo = workOrder.OrderNo;
        entity.ProductName = workOrder.ProductName;
        entity.ProcessName = request.ProcessName.Trim();
        entity.Quantity = request.Quantity;
        entity.Operator = request.Operator;
        entity.ReportTime = request.ReportTime ?? entity.ReportTime;
        entity.Remark = request.Remark;

        // 先冲销旧报工，再累计新报工
        await ApplyReportProgressAsync(oldWorkOrderId, oldProcessName, -oldQuantity);
        await ApplyReportProgressAsync(entity.WorkOrderId, entity.ProcessName, entity.Quantity);

        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteReportAsync(int id)
    {
        var entity = await _context.MesReports.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        using var tx = await _context.Database.BeginTransactionAsync();
        await ApplyReportProgressAsync(entity.WorkOrderId, entity.ProcessName, -entity.Quantity);
        _context.MesReports.Remove(entity);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    // ==================== 内部方法 ====================
    /// <summary>报工累计：同步工单与工单工序的完成数量</summary>
    private async Task ApplyReportProgressAsync(int workOrderId, string processName, int delta)
    {
        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == workOrderId);
        if (workOrder != null)
        {
            workOrder.CompletedQty = Math.Max(0, workOrder.CompletedQty + delta);
            if (workOrder.Status != "cancelled")
            {
                if (workOrder.CompletedQty >= workOrder.PlanQty)
                    workOrder.Status = "completed";
                else if (workOrder.CompletedQty > 0)
                    workOrder.Status = "producing";
                else
                    workOrder.Status = "pending";
            }
        }

        var process = await _context.MesWorkOrderProcesses.FirstOrDefaultAsync(
            x => x.WorkOrderId == workOrderId && x.ProcessName == processName);
        if (process != null)
        {
            process.CompletedQty = Math.Max(0, process.CompletedQty + delta);
            process.Status = ResolveProcessStatus(process.CompletedQty, process.PlanQty);
        }
    }

    private static string ResolveProcessStatus(int completed, int plan)
    {
        if (completed >= plan && plan > 0) return "completed";
        if (completed > 0) return "producing";
        return "pending";
    }

    private static MesReportDto ToDto(MesReport x) => new()
    {
        Id = x.Id,
        WorkOrderId = x.WorkOrderId,
        WorkOrderNo = x.WorkOrderNo,
        ProductName = x.ProductName,
        ProcessName = x.ProcessName,
        Quantity = x.Quantity,
        Operator = x.Operator,
        ReportTime = x.ReportTime,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
