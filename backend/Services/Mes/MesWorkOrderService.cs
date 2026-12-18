using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesWorkOrderService : IMesWorkOrderService
{
    private readonly AppDbContext _context;

    public MesWorkOrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MesWorkOrderDto>> GetWorkOrdersAsync()
    {
        return await _context.MesWorkOrders
            .OrderByDescending(x => x.Id)
            .Select(x => new MesWorkOrderDto
            {
                Id = x.Id,
                OrderNo = x.OrderNo,
                ProductName = x.ProductName,
                PlanQty = x.PlanQty,
                CompletedQty = x.CompletedQty,
                Status = x.Status,
                PlanStart = x.PlanStart,
                PlanEnd = x.PlanEnd,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesWorkOrderDto> CreateWorkOrderAsync(MesWorkOrderRequest request)
    {
        var entity = new MesWorkOrder
        {
            OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? GenerateOrderNo("MO") : request.OrderNo.Trim(),
            ProductName = request.ProductName.Trim(),
            PlanQty = request.PlanQty,
            CompletedQty = request.CompletedQty,
            Status = request.Status ?? "pending",
            PlanStart = request.PlanStart,
            PlanEnd = request.PlanEnd,
            Remark = request.Remark,
        };
        _context.MesWorkOrders.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateWorkOrderAsync(int id, MesWorkOrderRequest request)
    {
        var entity = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.OrderNo = string.IsNullOrWhiteSpace(request.OrderNo) ? entity.OrderNo : request.OrderNo.Trim();
        entity.ProductName = request.ProductName.Trim();
        entity.PlanQty = request.PlanQty;
        entity.CompletedQty = request.CompletedQty;
        entity.Status = request.Status ?? entity.Status;
        entity.PlanStart = request.PlanStart;
        entity.PlanEnd = request.PlanEnd;
        entity.Remark = request.Remark;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeWorkOrderStatusAsync(int id, string status)
    {
        var allowed = new[] { "pending", "producing", "completed", "cancelled" };
        if (!allowed.Contains(status)) return false;

        var entity = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Status = status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteWorkOrderAsync(int id)
    {
        var entity = await _context.MesWorkOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesWorkOrders.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static string GenerateOrderNo(string prefix)
        => $"{prefix}{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";

    private static MesWorkOrderDto ToDto(MesWorkOrder x) => new()
    {
        Id = x.Id,
        OrderNo = x.OrderNo,
        ProductName = x.ProductName,
        PlanQty = x.PlanQty,
        CompletedQty = x.CompletedQty,
        Status = x.Status,
        PlanStart = x.PlanStart,
        PlanEnd = x.PlanEnd,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
