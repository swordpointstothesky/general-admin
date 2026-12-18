using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== 出入库 ====================
public class ErpStockRecordDto
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BeforeQty { get; set; }
    public decimal AfterQty { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class ErpStockRecordRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择物料")]
    public int MaterialId { get; set; }

    public int? WarehouseId { get; set; }
    public int? LocationId { get; set; }

    [Required(ErrorMessage = "出入库类型不能为空")]
    public string Type { get; set; } = "in";

    [Range(0.01, double.MaxValue, ErrorMessage = "数量必须大于 0")]
    public decimal Quantity { get; set; }

    [MaxLength(500)] public string? Remark { get; set; }
}
