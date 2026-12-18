using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== 订单共用 ====================
public class ErpOrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择物料")]
    public int MaterialId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "数量必须大于 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "单价不能小于 0")]
    public decimal UnitPrice { get; set; }
}

public class ErpOrderItemDto
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
}

// ==================== 采购订单 ====================
public class ErpPurchaseOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
    public List<ErpOrderItemDto> Items { get; set; } = new();
}

public class ErpPurchaseOrderRequest
{
    [MaxLength(50)] public string? OrderNo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "请选择供应商")]
    public int SupplierId { get; set; }

    public DateTime? OrderDate { get; set; }
    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }

    [MinLength(1, ErrorMessage = "至少添加一行明细")]
    public List<ErpOrderItemRequest> Items { get; set; } = new();
}

// ==================== 销售订单 ====================
public class ErpSalesOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
    public List<ErpOrderItemDto> Items { get; set; } = new();
}

public class ErpSalesOrderRequest
{
    [MaxLength(50)] public string? OrderNo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "请选择客户")]
    public int CustomerId { get; set; }

    public DateTime? OrderDate { get; set; }
    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }

    [MinLength(1, ErrorMessage = "至少添加一行明细")]
    public List<ErpOrderItemRequest> Items { get; set; } = new();
}
