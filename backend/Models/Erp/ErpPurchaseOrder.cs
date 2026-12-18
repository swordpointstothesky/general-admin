namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 采购订单（多行明细）</summary>
public class ErpPurchaseOrder : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    /// <summary>合计金额</summary>
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    /// <summary>状态：draft / ordered / received / cancelled</summary>
    public string Status { get; set; } = "draft";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public List<ErpPurchaseOrderItem> Items { get; set; } = new();
}
