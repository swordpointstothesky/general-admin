using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpInventoryService : IErpInventoryService
{
    private readonly AppDbContext _context;

    public ErpInventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ErpStockRecordDto>> GetStockRecordsAsync()
    {
        return await _context.ErpStockRecords
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpStockRecordDto
            {
                Id = x.Id,
                MaterialId = x.MaterialId,
                MaterialName = x.MaterialName,
                WarehouseId = x.WarehouseId,
                WarehouseName = x.WarehouseName,
                LocationId = x.LocationId,
                LocationName = x.LocationName,
                Type = x.Type,
                Quantity = x.Quantity,
                BeforeQty = x.BeforeQty,
                AfterQty = x.AfterQty,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpStockRecordDto> CreateStockRecordAsync(ErpStockRecordRequest request)
    {
        if (request.Type != "in" && request.Type != "out")
            throw new InvalidOperationException("出入库类型无效");

        ErpWarehouse? warehouse = null;
        ErpLocation? location = null;
        if (request.WarehouseId is int warehouseId)
            warehouse = await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == warehouseId)
                ?? throw new InvalidOperationException("仓库不存在");
        if (request.LocationId is int locationId)
        {
            location = await _context.ErpLocations.FirstOrDefaultAsync(x => x.Id == locationId)
                ?? throw new InvalidOperationException("库位不存在");
            warehouse ??= await _context.ErpWarehouses.FirstOrDefaultAsync(x => x.Id == location.WarehouseId);
        }

        using var tx = await _context.Database.BeginTransactionAsync();

        var record = await ApplyStockAsync(
            request.MaterialId, request.Type, request.Quantity, request.Remark,
            warehouseId: warehouse?.Id, warehouseName: warehouse?.Name,
            locationId: location?.Id, locationName: location?.Name);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return ToDto(record);
    }

    public async Task<bool> DeleteStockRecordAsync(int id)
    {
        var record = await _context.ErpStockRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (record == null) return false;

        // 删除流水时反向冲销库存
        var material = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == record.MaterialId);
        if (material != null)
        {
            var delta = record.Type == "in" ? -record.Quantity : record.Quantity;
            material.StockQty += delta;
        }

        _context.ErpStockRecords.Remove(record);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>更新物料库存并写入出入库流水</summary>
    public async Task<ErpStockRecord> ApplyStockAsync(
        int materialId, string type, decimal quantity, string? remark, bool allowNegative = false,
        int? warehouseId = null, string? warehouseName = null,
        int? locationId = null, string? locationName = null)
    {
        var material = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == materialId)
            ?? throw new InvalidOperationException("物料不存在");

        if (type == "out" && !allowNegative && material.StockQty < quantity)
            throw new InvalidOperationException($"物料「{material.Name}」库存不足，当前库存 {material.StockQty}");

        var before = material.StockQty;
        material.StockQty = type == "in" ? before + quantity : before - quantity;

        var record = new ErpStockRecord
        {
            MaterialId = material.Id,
            MaterialName = material.Name,
            WarehouseId = warehouseId,
            WarehouseName = warehouseName,
            LocationId = locationId,
            LocationName = locationName,
            Type = type,
            Quantity = quantity,
            BeforeQty = before,
            AfterQty = material.StockQty,
            Remark = remark,
            CreateTime = DateTime.Now,
        };
        _context.ErpStockRecords.Add(record);

        return record;
    }

    private static ErpStockRecordDto ToDto(ErpStockRecord x) => new()
    {
        Id = x.Id,
        MaterialId = x.MaterialId,
        MaterialName = x.MaterialName,
        WarehouseId = x.WarehouseId,
        WarehouseName = x.WarehouseName,
        LocationId = x.LocationId,
        LocationName = x.LocationName,
        Type = x.Type,
        Quantity = x.Quantity,
        BeforeQty = x.BeforeQty,
        AfterQty = x.AfterQty,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
