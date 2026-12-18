using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== BOM ====================
public class ErpBomItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择物料")]
    public int MaterialId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "用量必须大于 0")]
    public decimal Quantity { get; set; }

    [MaxLength(20)] public string? Unit { get; set; }
}

public class ErpBomItemDto
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}

public class ErpBomRequest
{
    [Required(ErrorMessage = "BOM 编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "BOM 名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "请选择产出物料")]
    public int ProductMaterialId { get; set; }

    [MaxLength(20)] public string Version { get; set; } = "V1.0";
    [MaxLength(500)] public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;

    [MinLength(1, ErrorMessage = "至少添加一行组成物料")]
    public List<ErpBomItemRequest> Items { get; set; } = new();
}

public class ErpBomDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ProductMaterialId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
    public List<ErpBomItemDto> Items { get; set; } = new();
}
