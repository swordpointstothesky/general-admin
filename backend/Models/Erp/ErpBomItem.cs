namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP BOM 明细（组成物料）</summary>
public class ErpBomItem : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int BomId { get; set; }
    public ErpBom? Bom { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}
