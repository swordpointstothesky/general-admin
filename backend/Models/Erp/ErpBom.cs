namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP BOM 物料清单</summary>
public class ErpBom : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    /// <summary>产出物料（成品）</summary>
    public int ProductMaterialId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Version { get; set; } = "V1.0";
    public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public List<ErpBomItem> Items { get; set; } = new();
}
