using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesScheduleService : IMesScheduleService
{
    private readonly AppDbContext _context;

    public MesScheduleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MesScheduleDto>> GetSchedulesAsync()
    {
        return await _context.MesSchedules
            .OrderByDescending(x => x.Id)
            .Select(x => new MesScheduleDto
            {
                Id = x.Id,
                WorkOrderId = x.WorkOrderId,
                WorkOrderNo = x.WorkOrderNo,
                ProductName = x.ProductName,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.EquipmentName,
                PlanStart = x.PlanStart,
                PlanEnd = x.PlanEnd,
                Status = x.Status,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesScheduleDto> CreateScheduleAsync(MesScheduleRequest request)
    {
        if (request.PlanEnd < request.PlanStart)
            throw new InvalidOperationException("计划结束时间不能早于开始时间");

        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");
        var equipment = request.EquipmentId is int equipmentId
            ? await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == equipmentId)
            : null;

        var entity = new MesSchedule
        {
            WorkOrderId = workOrder.Id,
            WorkOrderNo = workOrder.OrderNo,
            ProductName = workOrder.ProductName,
            EquipmentId = equipment?.Id,
            EquipmentName = equipment?.Name,
            PlanStart = request.PlanStart,
            PlanEnd = request.PlanEnd,
            Status = request.Status ?? "planned",
            Remark = request.Remark,
        };
        _context.MesSchedules.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateScheduleAsync(int id, MesScheduleRequest request)
    {
        if (request.PlanEnd < request.PlanStart)
            throw new InvalidOperationException("计划结束时间不能早于开始时间");

        var entity = await _context.MesSchedules.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var workOrder = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == request.WorkOrderId)
            ?? throw new InvalidOperationException("生产工单不存在");
        var equipment = request.EquipmentId is int equipmentId
            ? await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == equipmentId)
            : null;

        entity.WorkOrderId = workOrder.Id;
        entity.WorkOrderNo = workOrder.OrderNo;
        entity.ProductName = workOrder.ProductName;
        entity.EquipmentId = equipment?.Id;
        entity.EquipmentName = equipment?.Name;
        entity.PlanStart = request.PlanStart;
        entity.PlanEnd = request.PlanEnd;
        entity.Status = request.Status ?? entity.Status;
        entity.Remark = request.Remark;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteScheduleAsync(int id)
    {
        var entity = await _context.MesSchedules.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesSchedules.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static MesScheduleDto ToDto(MesSchedule x) => new()
    {
        Id = x.Id,
        WorkOrderId = x.WorkOrderId,
        WorkOrderNo = x.WorkOrderNo,
        ProductName = x.ProductName,
        EquipmentId = x.EquipmentId,
        EquipmentName = x.EquipmentName,
        PlanStart = x.PlanStart,
        PlanEnd = x.PlanEnd,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
