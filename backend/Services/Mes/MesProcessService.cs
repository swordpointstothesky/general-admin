using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesProcessService : IMesProcessService
{
    private readonly AppDbContext _context;

    public MesProcessService(AppDbContext context)
    {
        _context = context;
    }

    // ==================== 工序定义 ====================
    public async Task<List<MesProcessDto>> GetProcessesAsync()
    {
        return await _context.MesProcesses
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Select(x => new MesProcessDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                SortOrder = x.SortOrder,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesProcessDto> CreateProcessAsync(MesProcessRequest request)
    {
        var entity = new MesProcess
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
        };
        _context.MesProcesses.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateProcessAsync(int id, MesProcessRequest request)
    {
        var entity = await _context.MesProcesses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProcessAsync(int id)
    {
        var entity = await _context.MesProcesses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesProcesses.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 工单工序 ====================
    public async Task<List<MesWorkOrderProcessDto>> GetWorkOrderProcessesAsync()
    {
        return await _context.MesWorkOrderProcesses
            .OrderByDescending(x => x.Id)
            .Select(x => new MesWorkOrderProcessDto
            {
                Id = x.Id,
                WorkOrderId = x.WorkOrderId,
                WorkOrderNo = x.WorkOrderNo,
                ProcessName = x.ProcessName,
                PlanQty = x.PlanQty,
                CompletedQty = x.CompletedQty,
                SortOrder = x.SortOrder,
                Status = x.Status,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesWorkOrderProcessDto> CreateWorkOrderProcessAsync(MesWorkOrderProcessRequest request)
    {
        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");

        var entity = new MesWorkOrderProcess
        {
            WorkOrderId = workOrder.Id,
            WorkOrderNo = workOrder.OrderNo,
            ProcessName = request.ProcessName.Trim(),
            PlanQty = request.PlanQty,
            CompletedQty = request.CompletedQty,
            SortOrder = request.SortOrder,
            Status = request.Status ?? ResolveStatus(request.CompletedQty, request.PlanQty),
            Remark = request.Remark,
        };
        _context.MesWorkOrderProcesses.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateWorkOrderProcessAsync(int id, MesWorkOrderProcessRequest request)
    {
        var entity = await _context.MesWorkOrderProcesses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");

        entity.WorkOrderId = workOrder.Id;
        entity.WorkOrderNo = workOrder.OrderNo;
        entity.ProcessName = request.ProcessName.Trim();
        entity.PlanQty = request.PlanQty;
        entity.CompletedQty = request.CompletedQty;
        entity.SortOrder = request.SortOrder;
        entity.Status = request.Status ?? ResolveStatus(request.CompletedQty, request.PlanQty);
        entity.Remark = request.Remark;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteWorkOrderProcessAsync(int id)
    {
        var entity = await _context.MesWorkOrderProcesses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesWorkOrderProcesses.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 内部方法 ====================
    private static string ResolveStatus(int completed, int plan)
    {
        if (completed >= plan && plan > 0) return "completed";
        if (completed > 0) return "producing";
        return "pending";
    }

    private static MesProcessDto ToDto(MesProcess x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        SortOrder = x.SortOrder,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };

    private static MesWorkOrderProcessDto ToDto(MesWorkOrderProcess x) => new()
    {
        Id = x.Id,
        WorkOrderId = x.WorkOrderId,
        WorkOrderNo = x.WorkOrderNo,
        ProcessName = x.ProcessName,
        PlanQty = x.PlanQty,
        CompletedQty = x.CompletedQty,
        SortOrder = x.SortOrder,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
