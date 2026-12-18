using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.Models;

/// <summary>
/// 子系统（平台管理 / ERP / MES / SCADA ...）
/// </summary>
public class AppSystem
{
    public int Id { get; set; }

    /// <summary>系统编码，唯一，如 platform / erp / mes / scada</summary>
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    [MaxLength(50)]
    public string? Icon { get; set; }

    /// <summary>切换系统后默认跳转的首页</summary>
    [MaxLength(100)]
    public string HomePath { get; set; } = "/dashboard";

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
