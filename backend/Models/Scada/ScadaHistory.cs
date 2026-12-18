namespace GeneralAdmin.Backend.Models.Scada;

/// <summary>SCADA 历史数据</summary>
public class ScadaHistory : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int PointId { get; set; }
    public string PointName { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime RecordTime { get; set; } = DateTime.UtcNow;
}
