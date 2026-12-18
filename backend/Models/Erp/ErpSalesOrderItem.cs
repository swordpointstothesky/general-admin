namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 销售订单明细</summary>
public class ErpSalesOrderItem : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int OrderId { get; set; }
    public ErpSalesOrder? Order { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
}
