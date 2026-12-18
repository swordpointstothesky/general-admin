namespace GeneralAdmin.Backend.Models.Mes;

/// <summary>MES 工序报工记录</summary>
public class MesReport : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Operator { get; set; }
    public DateTime ReportTime { get; set; } = DateTime.UtcNow;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
