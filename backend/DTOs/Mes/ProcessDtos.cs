using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 工序定义 ====================
public class MesProcessDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesProcessRequest
{
    [Required(ErrorMessage = "工序编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "工序名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

// ==================== 工单工序 ====================
public class MesWorkOrderProcessDto
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int PlanQty { get; set; }
    public int CompletedQty { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesWorkOrderProcessRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择生产工单")]
    public int WorkOrderId { get; set; }

    [Required(ErrorMessage = "工序名称不能为空")]
    [MaxLength(100)]
    public string ProcessName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "计划数量必须大于 0")]
    public int PlanQty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "完成数量不能小于 0")]
    public int CompletedQty { get; set; }

    public int SortOrder { get; set; }
    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
