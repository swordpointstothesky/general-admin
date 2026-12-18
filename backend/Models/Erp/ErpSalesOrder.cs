namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 销售订单（多行明细）</summary>
public class ErpSalesOrder : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    /// <summary>合计金额</summary>
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    /// <summary>状态：draft / ordered / shipped / cancelled</summary>
    public string Status { get; set; } = "draft";
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public List<ErpSalesOrderItem> Items { get; set; } = new();
}
