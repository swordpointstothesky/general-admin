namespace GeneralAdmin.Backend.DTOs.Scada;

// ==================== 历史曲线 ====================
public class ScadaHistoryDto
{
    public int Id { get; set; }
    public int PointId { get; set; }
    public string PointName { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime RecordTime { get; set; }
}
