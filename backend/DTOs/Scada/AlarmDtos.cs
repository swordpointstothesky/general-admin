namespace GeneralAdmin.Backend.DTOs.Scada;

// ==================== 报警 ====================
public class ScadaAlarmDto
{
    public int Id { get; set; }
    public int PointId { get; set; }
    public string PointName { get; set; } = string.Empty;
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime OccurTime { get; set; }
    public string? AckUser { get; set; }
    public DateTime? AckTime { get; set; }
    public DateTime? ClearTime { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ScadaAlarmActionRequest
{
    public string? User { get; set; }
    public string? Remark { get; set; }
}
