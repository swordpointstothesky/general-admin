using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs.Mes;

// ==================== 点检项目 ====================
public class MesCheckItemDto
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Standard { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesCheckItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择设备")]
    public int EquipmentId { get; set; }

    [Required(ErrorMessage = "点检项目不能为空")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)] public string? Standard { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

// ==================== 点检记录 ====================
public class MesCheckRecordDto
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string? Checker { get; set; }
    public DateTime CheckTime { get; set; }
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesCheckRecordRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择设备")]
    public int EquipmentId { get; set; }

    [Required(ErrorMessage = "点检项目不能为空")]
    [MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    public string? Result { get; set; }
    [MaxLength(50)] public string? Checker { get; set; }
    public DateTime? CheckTime { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}

// ==================== 保养计划 ====================
public class MesMaintenancePlanDto
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public int CycleDays { get; set; }
    public DateTime? LastDate { get; set; }
    public DateTime NextDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public DateTime CreateTime { get; set; }
}

public class MesMaintenancePlanRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "请选择设备")]
    public int EquipmentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "保养周期必须大于 0")]
    public int CycleDays { get; set; }

    public DateTime? LastDate { get; set; }
    public DateTime? NextDate { get; set; }
    public string? Status { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
