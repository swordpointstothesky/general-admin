using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpSalesService : IErpSalesService
{
    private readonly AppDbContext _context;
    private readonly IErpInventoryService _inventory;

    public ErpSalesService(AppDbContext context, IErpInventoryService inventory)
    {
        _context = context;
        _inventory = inventory;
    }

    // ==================== 销售订单 ====================
    public async Task<List<ErpSalesOrderDto>> GetSalesOrdersAsync()
    {
        var orders = await _context.ErpSalesOrders
            .Include(x => x.Items)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<ErpSalesOrderDto> CreateSalesOrderAsync(ErpSalesOrderRequest request)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行销售明细");

        var customer = await _context.ErpCustomers.FirstOrDefaultAsync(x => x.Id == request.CustomerId)
            ?? throw new InvalidOperationException("客户不存在");

        var status = request.Status ?? "draft";
        if (status == "shipped")
            throw new InvalidOperationException("请先保存订单，再执行出库操作");

        var items = await BuildItemsAsync(request.Items);
        var entity = new ErpSalesOrder
        {
            OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? GenerateOrderNo("SO") : request.OrderNo.Trim(),
            CustomerId = customer.Id,
            CustomerName = customer.Name,
            Amount = items.Sum(x => x.Amount),
            OrderDate = request.OrderDate ?? DateTime.Now,
            Status = status,
            Remark = request.Remark,
            Items = items,
        };
        _context.ErpSalesOrders.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateSalesOrderAsync(int id, ErpSalesOrderRequest request)
    {
        var entity = await _context.ErpSalesOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (entity.Status == "shipped") return false;
        if (request.Status == "shipped")
            throw new InvalidOperationException("请使用「出库」操作变更状态");
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行销售明细");

        var customer = await _context.ErpCustomers.FirstOrDefaultAsync(x => x.Id == request.CustomerId)
            ?? throw new InvalidOperationException("客户不存在");

        var items = await BuildItemsAsync(request.Items);

        entity.OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? entity.OrderNo : request.OrderNo.Trim();
        entity.CustomerId = customer.Id;
        entity.CustomerName = customer.Name;
        entity.Amount = items.Sum(x => x.Amount);
        entity.OrderDate = request.OrderDate ?? entity.OrderDate;
        entity.Status = request.Status ?? entity.Status;
        entity.Remark = request.Remark;

        _context.ErpSalesOrderItems.RemoveRange(entity.Items);
        entity.Items = items;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeSalesStatusAsync(int id, string status)
    {
        var allowed = new[] { "draft", "ordered", "shipped", "cancelled" };
        if (!allowed.Contains(status)) return false;

        var entity = await _context.ErpSalesOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (entity.Status == status) return true;

        using var tx = await _context.Database.BeginTransactionAsync();

        if (status == "shipped" && entity.Status != "shipped")
        {
            foreach (var item in entity.Items)
                await _inventory.ApplyStockAsync(item.MaterialId, "out", item.Quantity, $"销售出库 {entity.OrderNo}");
        }
        else if (entity.Status == "shipped" && status != "shipped")
        {
            foreach (var item in entity.Items)
                await _inventory.ApplyStockAsync(item.MaterialId, "in", item.Quantity, $"销售出库撤销 {entity.OrderNo}", allowNegative: true);
        }

        entity.Status = status;
        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteSalesOrderAsync(int id)
    {
        var entity = await _context.ErpSalesOrders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (entity.Status == "shipped") return false;
        _context.ErpSalesOrders.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 内部方法 ====================
    private async Task<List<ErpSalesOrderItem>> BuildItemsAsync(List<ErpOrderItemRequest> requestItems)
    {
        var result = new List<ErpSalesOrderItem>();
        foreach (var item in requestItems)
        {
            var material = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == item.MaterialId)
                ?? throw new InvalidOperationException("存在无效的物料，请重新选择");

            result.Add(new ErpSalesOrderItem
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

    private static ErpSalesOrderDto ToDto(ErpSalesOrder x) => new()
    {
        Id = x.Id,
        OrderNo = x.OrderNo,
        CustomerId = x.CustomerId,
        CustomerName = x.CustomerName,
        Amount = x.Amount,
        OrderDate = x.OrderDate,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
        Items = x.Items.OrderBy(i => i.Id).Select(ToDto).ToList(),
    };

    private static ErpOrderItemDto ToDto(ErpSalesOrderItem x) => new()
    {
        Id = x.Id,
        MaterialId = x.MaterialId,
        MaterialName = x.MaterialName,
        Quantity = x.Quantity,
        UnitPrice = x.UnitPrice,
        Amount = x.Amount,
    };
}
