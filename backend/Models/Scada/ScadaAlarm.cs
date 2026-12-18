namespace GeneralAdmin.Backend.Models.Scada;

/// <summary>SCADA 报警记录</summary>
public class ScadaAlarm : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int PointId { get; set; }
    public string PointName { get; set; } = string.Empty;
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    /// <summary>级别：info / warning / critical</summary>
    public string Level { get; set; } = "warning";
    public string Message { get; set; } = string.Empty;
    /// <summary>状态：active / acknowledged / cleared</summary>
    public string Status { get; set; } = "active";
    public DateTime OccurTime { get; set; } = DateTime.UtcNow;
    public string? AckUser { get; set; }
    public DateTime? AckTime { get; set; }
    public DateTime? ClearTime { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
