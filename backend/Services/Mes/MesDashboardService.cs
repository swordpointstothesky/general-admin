using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesDashboardService : IMesDashboardService
{
    private readonly AppDbContext _context;

    public MesDashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MesDashboardDto> GetDashboardAsync()
    {
        var workOrders = await _context.MesWorkOrders.ToListAsync();
        var equipments = await _context.MesEquipments.ToListAsync();
        var quality = await _context.MesQualityRecords.ToListAsync();
        var reports = await _context.MesReports.ToListAsync();
        var schedules = await _context.MesSchedules.ToListAsync();
        var plans = await _context.MesMaintenancePlans.ToListAsync();

        var inspectTotal = quality.Sum(x => x.InspectQty);
        var qualifiedTotal = quality.Sum(x => x.QualifiedQty);

        var today = DateTime.Today;
        var trend = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-6 + i))
            .Select(d => new MesDailyStatDto
            {
                Date = d.ToString("MM-dd"),
                Quantity = reports.Where(x => x.ReportTime.Date == d).Sum(x => x.Quantity),
            })
            .ToList();

        return new MesDashboardDto
        {
            WorkOrderTotal = workOrders.Count,
            WorkOrderPending = workOrders.Count(x => x.Status == "pending"),
            WorkOrderProducing = workOrders.Count(x => x.Status == "producing"),
            WorkOrderCompleted = workOrders.Count(x => x.Status == "completed"),

            EquipmentTotal = equipments.Count,
            EquipmentRunning = equipments.Count(x => x.Status == "running"),
            EquipmentStopped = equipments.Count(x => x.Status == "stopped"),
            EquipmentMaintenance = equipments.Count(x => x.Status == "maintenance"),

            PlanQtyTotal = workOrders.Sum(x => x.PlanQty),
            CompletedQtyTotal = workOrders.Sum(x => x.CompletedQty),
            InspectTotal = inspectTotal,
            QualifiedTotal = qualifiedTotal,
            PassRate = inspectTotal > 0 ? Math.Round((decimal)qualifiedTotal / inspectTotal * 100, 2) : 0,

            TodayReportQty = reports.Where(x => x.ReportTime.Date == today).Sum(x => x.Quantity),
            ScheduleUpcoming = schedules.Count(x => x.Status == "planned" || x.Status == "running"),
            MaintenanceDue = plans.Count(x => x.Status != "done" && x.NextDate.Date <= today),

            ReportTrend = trend,
            RecentWorkOrders = workOrders.OrderByDescending(x => x.Id).Take(8).Select(ToDto).ToList(),
        };
    }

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
