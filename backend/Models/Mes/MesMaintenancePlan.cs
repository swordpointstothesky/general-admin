namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 设备保养计划</summary>
public class MesMaintenancePlan : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    /// <summary>保养周期（天）</summary>
    public int CycleDays { get; set; }
    public DateTime? LastDate { get; set; }
    public DateTime NextDate { get; set; } = DateTime.UtcNow;
    /// <summary>状态：pending / done / overdue</summary>
    public string Status { get; set; } = "pending";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
