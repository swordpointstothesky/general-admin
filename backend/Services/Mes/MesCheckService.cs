using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesCheckService : IMesCheckService
{
    private readonly AppDbContext _context;

    public MesCheckService(AppDbContext context)
    {
        _context = context;
    }

    // ==================== 点检项目 ====================
    public async Task<List<MesCheckItemDto>> GetCheckItemsAsync()
    {
        return await _context.MesCheckItems
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Select(x => new MesCheckItemDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.EquipmentName,
                Name = x.Name,
                Standard = x.Standard,
                SortOrder = x.SortOrder,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesCheckItemDto> CreateCheckItemAsync(MesCheckItemRequest request)
    {
        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        var entity = new MesCheckItem
        {
            EquipmentId = equipment.Id,
            EquipmentName = equipment.Name,
            Name = request.Name.Trim(),
            Standard = request.Standard,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
        };
        _context.MesCheckItems.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateCheckItemAsync(int id, MesCheckItemRequest request)
    {
        var entity = await _context.MesCheckItems.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        entity.EquipmentId = equipment.Id;
        entity.EquipmentName = equipment.Name;
        entity.Name = request.Name.Trim();
        entity.Standard = request.Standard;
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCheckItemAsync(int id)
    {
        var entity = await _context.MesCheckItems.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesCheckItems.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 点检记录 ====================
    public async Task<List<MesCheckRecordDto>> GetCheckRecordsAsync()
    {
        return await _context.MesCheckRecords
            .OrderByDescending(x => x.Id)
            .Select(x => new MesCheckRecordDto
            {
                Id = x.Id,
                EquipmentId = x.EquipmentId,
                EquipmentName = x.EquipmentName,
                ItemName = x.ItemName,
                Result = x.Result,
                Checker = x.Checker,
                CheckTime = x.CheckTime,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesCheckRecordDto> CreateCheckRecordAsync(MesCheckRecordRequest request)
    {
        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        var entity = new MesCheckRecord
        {
            EquipmentId = equipment.Id,
            EquipmentName = equipment.Name,
            ItemName = request.ItemName.Trim(),
            Result = request.Result ?? "normal",
            Checker = request.Checker,
            CheckTime = request.CheckTime ?? DateTime.Now,
            Remark = request.Remark,
        };
        _context.MesCheckRecords.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateCheckRecordAsync(int id, MesCheckRecordRequest request)
    {
        var entity = await _context.MesCheckRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        entity.EquipmentId = equipment.Id;
        entity.EquipmentName = equipment.Name;
        entity.ItemName = request.ItemName.Trim();
        entity.Result = request.Result ?? entity.Result;
        entity.Checker = request.Checker;
        entity.CheckTime = request.CheckTime ?? entity.CheckTime;
        entity.Remark = request.Remark;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCheckRecordAsync(int id)
    {
        var entity = await _context.MesCheckRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesCheckRecords.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 保养计划 ====================
    public async Task<List<MesMaintenancePlanDto>> GetMaintenancePlansAsync()
    {
        var plans = await _context.MesMaintenancePlans
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return plans.Select(x => new MesMaintenancePlanDto
        {
            Id = x.Id,
            EquipmentId = x.EquipmentId,
            EquipmentName = x.EquipmentName,
            CycleDays = x.CycleDays,
            LastDate = x.LastDate,
            NextDate = x.NextDate,
            // 到期未保养自动标记为 overdue
            Status = x.Status != "done" && x.NextDate.Date < DateTime.Today ? "overdue" : x.Status,
            Remark = x.Remark,
            CreateTime = x.CreateTime,
        }).ToList();
    }

    public async Task<MesMaintenancePlanDto> CreateMaintenancePlanAsync(MesMaintenancePlanRequest request)
    {
        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        var nextDate = request.NextDate
            ?? (request.LastDate?.AddDays(request.CycleDays) ?? DateTime.Today.AddDays(request.CycleDays));

        var entity = new MesMaintenancePlan
        {
            EquipmentId = equipment.Id,
            EquipmentName = equipment.Name,
            CycleDays = request.CycleDays,
            LastDate = request.LastDate,
            NextDate = nextDate,
            Status = request.Status ?? "pending",
            Remark = request.Remark,
        };
        _context.MesMaintenancePlans.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateMaintenancePlanAsync(int id, MesMaintenancePlanRequest request)
    {
        var entity = await _context.MesMaintenancePlans.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var equipment = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == request.EquipmentId)
            ?? throw new InvalidOperationException("设备不存在");

        entity.EquipmentId = equipment.Id;
        entity.EquipmentName = equipment.Name;
        entity.CycleDays = request.CycleDays;
        entity.LastDate = request.LastDate;
        entity.NextDate = request.NextDate
            ?? (request.LastDate?.AddDays(request.CycleDays) ?? entity.NextDate);
        entity.Status = request.Status ?? entity.Status;
        entity.Remark = request.Remark;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteMaintenancePlanAsync(int id)
    {
        var entity = await _context.MesMaintenancePlans.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesMaintenancePlans.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>完成一次保养：把上次保养日设为今天，并顺延下次日期</summary>
    public async Task<bool> CompleteMaintenanceAsync(int id)
    {
        var entity = await _context.MesMaintenancePlans.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var today = DateTime.Today;
        entity.LastDate = today;
        entity.NextDate = today.AddDays(entity.CycleDays);
        entity.Status = "pending";
        await _context.SaveChangesAsync();
        return true;
    }

    private static MesCheckItemDto ToDto(MesCheckItem x) => new()
    {
        Id = x.Id,
        EquipmentId = x.EquipmentId,
        EquipmentName = x.EquipmentName,
        Name = x.Name,
        Standard = x.Standard,
        SortOrder = x.SortOrder,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };

    private static MesCheckRecordDto ToDto(MesCheckRecord x) => new()
    {
        Id = x.Id,
        EquipmentId = x.EquipmentId,
        EquipmentName = x.EquipmentName,
        ItemName = x.ItemName,
        Result = x.Result,
        Checker = x.Checker,
        CheckTime = x.CheckTime,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };

    private static MesMaintenancePlanDto ToDto(MesMaintenancePlan x) => new()
    {
        Id = x.Id,
        EquipmentId = x.EquipmentId,
        EquipmentName = x.EquipmentName,
        CycleDays = x.CycleDays,
        LastDate = x.LastDate,
        NextDate = x.NextDate,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
