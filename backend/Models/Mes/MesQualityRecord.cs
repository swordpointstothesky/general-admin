namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 质量检验记录</summary>
public class MesQualityRecord : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int InspectQty { get; set; }
    public int QualifiedQty { get; set; }
    public int DefectQty { get; set; }
    /// <summary>结果：pass / fail</summary>
    public string Result { get; set; } = "pass";
    public string? Inspector { get; set; }
    public DateTime InspectDate { get; set; } = DateTime.UtcNow;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
