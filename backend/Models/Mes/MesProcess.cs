namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 工序定义</summary>
public class MesProcess : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
