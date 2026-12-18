namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 设备点检项目</summary>
public class MesCheckItem : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Standard { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
