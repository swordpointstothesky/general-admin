namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 生产工单</summary>
public class MesWorkOrder : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int PlanQty { get; set; }
    public int CompletedQty { get; set; }
    /// <summary>状态：pending / producing / completed / cancelled</summary>
    public string Status { get; set; } = "pending";
    public DateTime? PlanStart { get; set; }
    public DateTime? PlanEnd { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
