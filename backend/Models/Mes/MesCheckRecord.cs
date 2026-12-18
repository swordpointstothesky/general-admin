namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 设备点检记录</summary>
public class MesCheckRecord : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    /// <summary>结果：normal / abnormal</summary>
    public string Result { get; set; } = "normal";
    public string? Checker { get; set; }
    public DateTime CheckTime { get; set; } = DateTime.UtcNow;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
