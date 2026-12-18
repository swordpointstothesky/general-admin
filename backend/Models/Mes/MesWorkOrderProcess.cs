namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 工单工序（工单下的工序执行进度）</summary>
public class MesWorkOrderProcess : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int PlanQty { get; set; }
    public int CompletedQty { get; set; }
    public int SortOrder { get; set; }
    /// <summary>状态：pending / producing / completed</summary>
    public string Status { get; set; } = "pending";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
