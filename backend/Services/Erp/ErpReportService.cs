using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpReportService : IErpReportService
{
    private readonly AppDbContext _context;

    public ErpReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ErpReportDto> GetReportAsync()
    {
        // 统计最近 6 个月（含本月）
        var months = Enumerable.Range(0, 6)
            .Select(i => DateTime.Now.AddMonths(-i))
            .Select(d => new DateTime(d.Year, d.Month, 1))
            .OrderBy(d => d)
            .ToList();
        var start = months.First();

        var purchases = await _context.ErpPurchaseOrders
            .Where(x => x.OrderDate >= start && x.Status != "cancelled")
            .Select(x => new { x.OrderDate, x.Amount })
            .ToListAsync();
        var sales = await _context.ErpSalesOrders
            .Where(x => x.OrderDate >= start && x.Status != "cancelled")
            .Select(x => new { x.OrderDate, x.Amount })
            .ToListAsync();

        List<ErpMonthlyStatDto> BuildMonthly(IEnumerable<(DateTime Date, decimal Amount)> source)
            => months.Select(m => new ErpMonthlyStatDto
            {
                Month = m.ToString("yyyy-MM"),
                Amount = source.Where(x => x.Date.Year == m.Year && x.Date.Month == m.Month).Sum(x => x.Amount),
                Count = source.Count(x => x.Date.Year == m.Year && x.Date.Month == m.Month),
            }).ToList();

        var materials = await _context.ErpMaterials.ToListAsync();
        var topMaterials = materials
            .OrderByDescending(x => x.StockQty * x.Price)
            .Take(8)
            .Select(x => new ErpTopMaterialDto
            {
                Name = x.Name,
                StockQty = x.StockQty,
                Amount = Math.Round(x.StockQty * x.Price, 2),
            })
            .ToList();

        return new ErpReportDto
        {
            MonthlyPurchases = BuildMonthly(purchases.Select(x => (x.OrderDate, x.Amount))),
            MonthlySales = BuildMonthly(sales.Select(x => (x.OrderDate, x.Amount))),
            InventoryTotalQty = materials.Sum(x => x.StockQty),
            InventoryTotalAmount = Math.Round(materials.Sum(x => x.StockQty * x.Price), 2),
            MaterialCount = materials.Count,
            CustomerCount = await _context.ErpCustomers.CountAsync(),
            SupplierCount = await _context.ErpSuppliers.CountAsync(),
            TopMaterials = topMaterials,
        };
    }
}
