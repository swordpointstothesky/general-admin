using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpWarehouseService : IErpWarehouseService
{
    private readonly AppDbContext _context;

    public ErpWarehouseService(AppDbContext context)
    {
        _context = context;
    }

    // ==================== 仓库 ====================
    public async Task<List<ErpWarehouseDto>> GetWarehousesAsync()
    {
        return await _context.ErpWarehouses
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpWarehouseDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Address = x.Address,
                Remark = x.Remark,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpWarehouseDto> CreateWarehouseAsync(ErpWarehouseRequest request)
    {
        var entity = new ErpWarehouse
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Address = request.Address,
            Remark = request.Remark,
            IsActive = request.IsActive,
        };
        _context.ErpWarehouses.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateWarehouseAsync(int id, ErpWarehouseRequest request)
    {
        var entity = await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.Address = request.Address;
        entity.Remark = request.Remark;
        entity.IsActive = request.IsActive;

        // 同步库位中冗余的仓库名称
        var locations = await _context.ErpLocations.Where(x => x.WarehouseId == id).ToListAsync();
        foreach (var loc in locations) loc.WarehouseName = entity.Name;
        var records = await _context.ErpStockRecords.Where(x => x.WarehouseId == id).ToListAsync();
        foreach (var rec in records) rec.WarehouseName = entity.Name;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteWarehouseAsync(int id)
    {
        var entity = await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (await _context.ErpLocations.AnyAsync(x => x.WarehouseId == id))
            throw new InvalidOperationException("该仓库下存在库位，请先删除库位");

        _context.ErpWarehouses.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 库位 ====================
    public async Task<List<ErpLocationDto>> GetLocationsAsync()
    {
        return await _context.ErpLocations
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpLocationDto
            {
                Id = x.Id,
                WarehouseId = x.WarehouseId,
                WarehouseName = x.WarehouseName,
                Code = x.Code,
                Name = x.Name,
                Remark = x.Remark,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpLocationDto> CreateLocationAsync(ErpLocationRequest request)
    {
        var warehouse = await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == request.WarehouseId)
            ?? throw new InvalidOperationException("仓库不存在");

        var entity = new ErpLocation
        {
            WarehouseId = warehouse.Id,
            WarehouseName = warehouse.Name,
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Remark = request.Remark,
            IsActive = request.IsActive,
        };
        _context.ErpLocations.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateLocationAsync(int id, ErpLocationRequest request)
    {
        var entity = await _context.ErpLocations.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var warehouse = await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == request.WarehouseId)
            ?? throw new InvalidOperationException("仓库不存在");

        entity.WarehouseId = warehouse.Id;
        entity.WarehouseName = warehouse.Name;
        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.Remark = request.Remark;
        entity.IsActive = request.IsActive;

        var records = await _context.ErpStockRecords.Where(x => x.LocationId == id).ToListAsync();
        foreach (var rec in records) rec.LocationName = entity.Name;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteLocationAsync(int id)
    {
        var entity = await _context.ErpLocations.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.ErpLocations.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ErpWarehouseDto ToDto(ErpWarehouse x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Address = x.Address,
        Remark = x.Remark,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };

    private static ErpLocationDto ToDto(ErpLocation x) => new()
    {
        Id = x.Id,
        WarehouseId = x.WarehouseId,
        WarehouseName = x.WarehouseName,
        Code = x.Code,
        Name = x.Name,
        Remark = x.Remark,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };
}
