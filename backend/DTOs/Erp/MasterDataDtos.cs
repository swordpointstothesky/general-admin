using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== 客户 ====================
public class ErpCustomerDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpCustomerRequest
{
    [Required(ErrorMessage = "客户编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "客户名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)] public string? Contact { get; set; }
    [MaxLength(50)] public string? Phone { get; set; }
    [MaxLength(200)] public string? Address { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
}

// ==================== 供应商 ====================
public class ErpSupplierDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpSupplierRequest
{
    [Required(ErrorMessage = "供应商编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "供应商名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)] public string? Contact { get; set; }
    [MaxLength(50)] public string? Phone { get; set; }
    [MaxLength(200)] public string? Address { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
}

// ==================== 物料 ====================
public class ErpMaterialDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Spec { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal StockQty { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpMaterialRequest
{
    [Required(ErrorMessage = "物料编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "物料名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)] public string? Spec { get; set; }

    [Required(ErrorMessage = "单位不能为空")]
    [MaxLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "类别不能为空")]
    [MaxLength(20)]
    public string Category { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "单价不能小于 0")]
    public decimal Price { get; set; }

    public decimal StockQty { get; set; }
    public bool IsActive { get; set; } = true;
}
