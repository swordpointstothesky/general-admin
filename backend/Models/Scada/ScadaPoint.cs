namespace GeneralAdmin.Backend.Models.Scada;

/// <summary>SCADA 监测点（关联 MES 设备）</summary>
public class ScadaPoint : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }
    public decimal CurrentValue { get; set; }
    /// <summary>状态：normal / alarm</summary>
    public string Status { get; set; } = "normal";
    public DateTime UpdateTime { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
