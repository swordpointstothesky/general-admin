namespace GeneralAdmin.Backend.Common;

public static class MenuDefinitions
{
    public static readonly List<MenuDefinition> All = new()
    {
        // ===== 平台管理 =====
        new("仪表盘", "/dashboard", "LayoutDashboard", 1, null),
        new("系统管理", "/system", "Settings", 2, null, null),
        new("开发工具", "/dev", "Code", 3, null),
        new("日志管理", "/log", "FileText", 4, null),

        // ===== 仪表盘子菜单 =====
        new("监控页", "/dashboard/monitor", "Activity", 1, "/dashboard"),
        new("工作台", "/dashboard/workplace", "Briefcase", 2, "/dashboard"),

        // ===== 系统管理子菜单（全局：所有系统都显示，用于管理当前系统的角色/菜单） =====
        new("用户管理", "/users", "Users", 1, "/system", null),
        new("角色管理", "/roles", "Shield", 2, "/system", null),
        new("数据字典", "/dict", "BookOpen", 3, "/system", null),
        new("消息通知", "/notifications", "Bell", 4, "/system", null),
        new("站内消息", "/chat", "MessageCircle", 5, "/system", null),
        new("菜单管理", "/menus", "ListTree", 6, "/system", null),

        // ===== 开发工具子菜单 =====
        new("代码生成器", "/generator", "Code", 1, "/dev"),

        // ===== 日志管理子菜单 =====
        new("操作日志", "/logs", "FileText", 1, "/log"),

        // ===== ERP 系统 =====
        new("业务管理", "/business", "Briefcase", 1, null, SystemDefinitions.Erp),
        new("学生管理", "/students", "GraduationCap", 1, "/business", SystemDefinitions.Erp),
        new("老师管理", "/teachers", "UserCog", 2, "/business", SystemDefinitions.Erp),
        new("基础资料", "/erp/master-data", "BookUser", 3, "/business", SystemDefinitions.Erp),
        new("采购管理", "/erp/purchase", "ShoppingCart", 4, "/business", SystemDefinitions.Erp),
        new("销售管理", "/erp/sales", "TrendingUp", 5, "/business", SystemDefinitions.Erp),
        new("库存管理", "/erp/inventory", "Boxes", 6, "/business", SystemDefinitions.Erp),
        new("仓库管理", "/erp/warehouse", "Warehouse", 7, "/business", SystemDefinitions.Erp),
        new("BOM 管理", "/erp/bom", "Package", 8, "/business", SystemDefinitions.Erp),
        new("报表分析", "/erp/report", "BarChart3", 9, "/business", SystemDefinitions.Erp),

        // ===== MES 系统 =====
        new("生产制造", "/production", "Factory", 1, null, SystemDefinitions.Mes),
        new("生产工单", "/mes/work-orders", "ClipboardList", 1, "/production", SystemDefinitions.Mes),
        new("设备监控", "/mes/equipment", "Cpu", 2, "/production", SystemDefinitions.Mes),
        new("质量追溯", "/mes/trace", "SearchCheck", 3, "/production", SystemDefinitions.Mes),
        new("工序报工", "/mes/process-report", "Workflow", 4, "/production", SystemDefinitions.Mes),
        new("生产排产", "/mes/scheduling", "CalendarClock", 5, "/production", SystemDefinitions.Mes),
        new("设备点检", "/mes/equipment-check", "Wrench", 6, "/production", SystemDefinitions.Mes),
        new("生产看板", "/mes/dashboard", "Gauge", 7, "/production", SystemDefinitions.Mes),

        // ===== SCADA 系统 =====
        new("设备监控大屏", "/monitor", "Monitor", 1, null, SystemDefinitions.Scada),
        new("实时监控", "/scada/realtime", "Activity", 1, "/monitor", SystemDefinitions.Scada),
        new("报警中心", "/scada/alarm", "BellRing", 2, "/monitor", SystemDefinitions.Scada),
        new("历史曲线", "/scada/history", "LineChart", 3, "/monitor", SystemDefinitions.Scada),
    };
}

public record MenuDefinition(
    string Name,
    string Path,
    string? Icon,
    int SortOrder,
    string? ParentPath,   // 用父菜单的 Path 关联，比 Id 更稳定
    string? SystemCode = SystemDefinitions.Platform   // null 表示所有系统通用
);
