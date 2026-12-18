using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 生产排产 ====================
public class MesScheduleDto
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int? EquipmentId { get; set; }
    public string? EquipmentName { get; set; }
    public DateTime PlanStart { get; set; }
    public DateTime PlanEnd { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesScheduleRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择生产工单")]
    public int WorkOrderId { get; set; }

    public int? EquipmentId { get; set; }

    [Required(ErrorMessage = "请选择计划开始时间")]
    public DateTime PlanStart { get; set; }

    [Required(ErrorMessage = "请选择计划结束时间")]
    public DateTime PlanEnd { get; set; }

    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
