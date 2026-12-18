namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 出入库流水</summary>
public class ErpStockRecord : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    /// <summary>类型：in 入库 / out 出库</summary>
    public string Type { get; set; } = "in";
    public decimal Quantity { get; set; }
    public decimal BeforeQty { get; set; }
    public decimal AfterQty { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
