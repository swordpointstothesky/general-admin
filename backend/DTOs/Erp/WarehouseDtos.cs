using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== 仓库 / 库位 ====================
public class ErpWarehouseDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpWarehouseRequest
{
    [Required(ErrorMessage = "仓库编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "仓库名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)] public string? Address { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ErpLocationDto
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpLocationRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择所属仓库")]
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "库位编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "库位名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)] public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
}
