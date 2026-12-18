using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 设备 ====================
public class MesEquipmentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ProductionLine { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesEquipmentRequest
{
    [Required(ErrorMessage = "设备编码不能为空")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "设备名称不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)] public string? ProductionLine { get; set; }
    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
