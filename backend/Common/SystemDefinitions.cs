namespace GeneralAdmin.Backend.Common;

/// <summary>
/// 子系统配置：新增系统只需在这里加一行，启动时自动同步到数据库
/// </summary>
public static class SystemDefinitions
{
    public const string Platform = "platform";
    public const string Erp = "erp";
    public const string Mes = "mes";
    public const string Scada = "scada";

    public static readonly List<SystemDefinition> All = new()
    {
        new(Platform, "平台管理", "用户、角色、菜单等基础配置", "Settings", 1, "/dashboard"),
        new(Erp, "ERP 系统", "采购、销售、库存与业务数据", "Briefcase", 2, "/erp/purchase"),
        new(Mes, "MES 系统", "生产工单、设备与质量追溯", "Factory", 3, "/mes/work-orders"),
        new(Scada, "SCADA 系统", "实时监控、报警与历史曲线", "Monitor", 4, "/scada/realtime"),
    };
}

public record SystemDefinition(
    string Code,
    string Name,
    string Description,
    string? Icon,
    int SortOrder,
    string HomePath
);
