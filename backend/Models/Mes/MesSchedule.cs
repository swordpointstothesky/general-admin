namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 生产排产</summary>
public class MesSchedule : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int? EquipmentId { get; set; }
    public string? EquipmentName { get; set; }
    public DateTime PlanStart { get; set; }
    public DateTime PlanEnd { get; set; }
    /// <summary>状态：planned / running / finished / cancelled</summary>
    public string Status { get; set; } = "planned";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
