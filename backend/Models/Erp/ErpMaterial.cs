namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 物料</summary>
public class ErpMaterial : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Spec { get; set; }
    public string Unit { get; set; } = string.Empty;
    /// <summary>类别：成品 / 原材料</summary>
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal StockQty { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
