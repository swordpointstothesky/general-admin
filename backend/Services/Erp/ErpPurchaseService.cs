using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpPurchaseService : IErpPurchaseService
{
    private readonly AppDbContext _context;
    private readonly IErpInventoryService _inventory;

    public ErpPurchaseService(AppDbContext context, IErpInventoryService inventory)
    {
        _context = context;
        _inventory = inventory;
    }

    // ==================== 采购订单 ====================
    public async Task<List<ErpPurchaseOrderDto>> GetPurchaseOrdersAsync()
    {
        var orders = await _context.ErpPurchaseOrders
            .Include(x => x.Items)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<ErpPurchaseOrderDto> CreatePurchaseOrderAsync(ErpPurchaseOrderRequest request)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行采购明细");

        var supplier = await _context.ErpSuppliers.FirstOrDefaultAsync(x => x.Id == request.SupplierId)
            ?? throw new InvalidOperationException("供应商不存在");

        var status = request.Status ?? "draft";
        if (status == "received")
            throw new InvalidOperationException("请先保存订单，再执行入库操作");

        var items = await BuildItemsAsync(request.Items);
        var entity = new ErpPurchaseOrder
        {
            OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? GenerateOrderNo("PO") : request.OrderNo.Trim(),
            SupplierId = supplier.Id,
            SupplierName = supplier.Name,
            Amount = items.Sum(x => x.Amount),
            OrderDate = request.OrderDate ?? DateTime.Now,
            Status = status,
            Remark = request.Remark,
            Items = items,
        };
        _context.ErpPurchaseOrders.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdatePurchaseOrderAsync(int id, ErpPurchaseOrderRequest request)
    {
        var entity = await _context.ErpPurchaseOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        // 已入库订单不允许直接编辑，请先撤销状态
        if (entity.Status == "received") return false;
        if (request.Status == "received")
            throw new InvalidOperationException("请使用「入库」操作变更状态");
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行采购明细");

        var supplier = await _context.ErpSuppliers.FirstOrDefaultAsync(x => x.Id == request.SupplierId)
            ?? throw new InvalidOperationException("供应商不存在");

        var items = await BuildItemsAsync(request.Items);

        entity.OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? entity.OrderNo : request.OrderNo.Trim();
        entity.SupplierId = supplier.Id;
        entity.SupplierName = supplier.Name;
        entity.Amount = items.Sum(x => x.Amount);
        entity.OrderDate = request.OrderDate ?? entity.OrderDate;
        entity.Status = request.Status ?? entity.Status;
        entity.Remark = request.Remark;

        _context.ErpPurchaseOrderItems.RemoveRange(entity.Items);
        entity.Items = items;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePurchaseStatusAsync(int id, string status)
    {
        var allowed = new[] { "draft", "ordered", "received", "cancelled" };
        if (!allowed.Contains(status)) return false;

        var entity = await _context.ErpPurchaseOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (entity.Status == status) return true;

        using var tx = await _context.Database.BeginTransactionAsync();

        if (status == "received" && entity.Status != "received")
        {
            foreach (var item in entity.Items)
                await _inventory.ApplyStockAsync(item.MaterialId, "in", item.Quantity, $"采购入库 {entity.OrderNo}");
        }
        else if (entity.Status == "received" && status != "received")
        {
            // 撤销入库时反向冲减
            foreach (var item in entity.Items)
                await _inventory.ApplyStockAsync(item.MaterialId, "out", item.Quantity, $"采购入库撤销 {entity.OrderNo}", allowNegative: true);
        }

        entity.Status = status;
        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> DeletePurchaseOrderAsync(int id)
    {
        var entity = await _context.ErpPurchaseOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (entity.Status == "received") return false;
        _context.ErpPurchaseOrders.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 内部方法 ====================
    private async Task<List<ErpPurchaseOrderItem>> BuildItemsAsync(List<ErpOrderItemRequest> requestItems)
    {
        var result = new List<ErpPurchaseOrderItem>();
        foreach (var item in requestItems)
        {
            var material = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == item.MaterialId)
                ?? throw new InvalidOperationException("存在无效的物料，请重新选择");

            result.Add(new ErpPurchaseOrderItem
            {
                MaterialId = material.Id,
                MaterialName = material.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Amount = Math.Round(item.Quantity * item.UnitPrice, 2),
            });
        }
        return result;
    }

    private static string GenerateOrderNo(string prefix)
        => $"{prefix}{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";

    private static ErpPurchaseOrderDto ToDto(ErpPurchaseOrder x) => new()
    {
        Id = x.Id,
        OrderNo = x.OrderNo,
        SupplierId = x.SupplierId,
        SupplierName = x.SupplierName,
        Amount = x.Amount,
        OrderDate = x.OrderDate,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
        Items = x.Items.OrderBy(i => i.Id).Select(ToDto).ToList(),
    };

    private static ErpOrderItemDto ToDto(ErpPurchaseOrderItem x) => new()
    {
        Id = x.Id,
        MaterialId = x.MaterialId,
        MaterialName = x.MaterialName,
        Quantity = x.Quantity,
        UnitPrice = x.UnitPrice,
        Amount = x.Amount,
    };
}
