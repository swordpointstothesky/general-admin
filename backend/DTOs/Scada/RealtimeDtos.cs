namespace GeneralAdmin.Backend.DTOs.Scada;

// ==================== 监测点 ====================
public class ScadaPointDto
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }
    public decimal CurrentValue { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime UpdateTime { get; set; }
}

public class ScadaEquipmentDto
{
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    /// <summary>设备状态：normal / alarm（按监测点聚合）</summary>
    public string Status { get; set; } = string.Empty;
    public List<ScadaPointDto> Points { get; set; } = new();
}

public class ScadaOverviewDto
{
    public List<ScadaEquipmentDto> Equipments { get; set; } = new();
    public int TotalPoints { get; set; }
    public int NormalPoints { get; set; }
    public int AlarmPoints { get; set; }
    public int ActiveAlarms { get; set; }
    public DateTime UpdateTime { get; set; }
}
