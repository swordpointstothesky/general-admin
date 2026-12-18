using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 报工记录 ====================
public class MesReportDto
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Operator { get; set; }
    public DateTime ReportTime { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesReportRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择生产工单")]
    public int WorkOrderId { get; set; }

    [Required(ErrorMessage = "工序名称不能为空")]
    [MaxLength(100)]
    public string ProcessName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "报工数量必须大于 0")]
    public int Quantity { get; set; }

    [MaxLength(50)] public string? Operator { get; set; }
    public DateTime? ReportTime { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
