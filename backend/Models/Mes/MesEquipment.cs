namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 设备</summary>
public class MesEquipment : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ProductionLine { get; set; }
    /// <summary>状态：running / stopped / maintenance</summary>
    public string Status { get; set; } = "stopped";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
