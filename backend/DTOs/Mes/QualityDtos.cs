using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 质量追溯 ====================
public class MesQualityRecordDto
{
    public int Id { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int InspectQty { get; set; }
    public int QualifiedQty { get; set; }
    public int DefectQty { get; set; }
    public string Result { get; set; } = string.Empty;
    public string? Inspector { get; set; }
    public DateTime InspectDate { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesQualityRecordRequest
{
    [Required(ErrorMessage = "工单号不能为空")]
    [MaxLength(50)]
    public string WorkOrderNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "产品名称不能为空")]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "检验数量必须大于 0")]
    public int InspectQty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "合格数量不能小于 0")]
    public int QualifiedQty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "不良数量不能小于 0")]
    public int DefectQty { get; set; }

    public string? Result { get; set; }
    [MaxLength(50)] public string? Inspector { get; set; }
    public DateTime? InspectDate { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
