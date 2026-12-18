namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 生产看板 ====================
public class MesDailyStatDto
{
    public string Date { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class MesDashboardDto
{
    public int WorkOrderTotal { get; set; }
    public int WorkOrderPending { get; set; }
    public int WorkOrderProducing { get; set; }
    public int WorkOrderCompleted { get; set; }

    public int EquipmentTotal { get; set; }
    public int EquipmentRunning { get; set; }
    public int EquipmentStopped { get; set; }
    public int EquipmentMaintenance { get; set; }

    public int PlanQtyTotal { get; set; }
    public int CompletedQtyTotal { get; set; }
    public decimal PassRate { get; set; }
    public int InspectTotal { get; set; }
    public int QualifiedTotal { get; set; }

    public int TodayReportQty { get; set; }
    public int ScheduleUpcoming { get; set; }
    public int MaintenanceDue { get; set; }

    public List<MesDailyStatDto> ReportTrend { get; set; } = new();
    public List<MesWorkOrderDto> RecentWorkOrders { get; set; } = new();
}
