using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 生产工单 ====================
public class MesWorkOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int PlanQty { get; set; }
    public int CompletedQty { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? PlanStart { get; set; }
    public DateTime? PlanEnd { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesWorkOrderRequest
{
    [MaxLength(50)] public string? OrderNo { get; set; }

    [Required(ErrorMessage = "产品名称不能为空")]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "计划数量必须大于 0")]
    public int PlanQty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "完成数量不能小于 0")]
    public int CompletedQty { get; set; }

    public string? Status { get; set; }
    public DateTime? PlanStart { get; set; }
    public DateTime? PlanEnd { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
