namespace GeneralAdmin.Backend.Common;

/// <summary>
/// 权限定义：集中管理所有权限
/// 新增权限时，只需在这里加一行
/// </summary>
public static class PermissionDefinitions
{
    public static readonly List<PermissionDefinition> All = new()
    {
        // ===== 仪表盘 =====
        new("dashboard:view", "查看仪表盘", "仪表盘"),

        // ===== 用户管理 =====
        new("user:view", "查看用户", "用户管理"),
        new("user:create", "创建用户", "用户管理"),
        new("user:edit", "编辑用户", "用户管理"),
        new("user:delete", "删除用户", "用户管理"),
        new("user:import", "导入用户", "用户管理"),
        new("user:export", "导出用户", "用户管理"),
        new("user:assign-role", "分配角色", "用户管理"),

        // ===== 角色管理 =====
        new("role:view", "查看角色", "角色管理"),
        new("role:create", "创建角色", "角色管理"),
        new("role:edit", "编辑角色", "角色管理"),
        new("role:delete", "删除角色", "角色管理"),

        // ===== 菜单管理 =====
        new("menu:view", "查看菜单", "菜单管理"),
        new("menu:create", "创建菜单", "菜单管理"),
        new("menu:edit", "编辑菜单", "菜单管理"),
        new("menu:delete", "删除菜单", "菜单管理"),

        // ===== 数据字典 =====
        new("dict:view", "查看字典", "数据字典"),
        new("dict:create", "创建字典", "数据字典"),
        new("dict:edit", "编辑字典", "数据字典"),
        new("dict:delete", "删除字典", "数据字典"),

        // ===== 操作日志 =====
        new("log:view", "查看日志", "操作日志"),
        new("log:delete", "删除日志", "操作日志"),

        // ===== 消息通知 =====
        new("notification:view", "查看通知", "消息通知"),
        new("notification:publish", "发布通知", "消息通知"),
        new("notification:delete", "删除通知", "消息通知"),

        // ===== 代码生成器 =====
        new("generator:view", "查看生成器", "代码生成器"),
        new("generator:generate", "生成代码", "代码生成器"),

        // ===== 文件管理 =====
        new("file:upload", "上传文件", "文件管理"),
        new("file:delete", "删除文件", "文件管理"),

        // ===== 站内消息 =====
        new("chat:view", "查看消息", "站内消息"),
        new("chat:send", "发送消息", "站内消息"),

        // ===== 学生管理 =====
        new("student:view", "查看学生", "学生管理"),
        new("student:create", "创建学生", "学生管理"),
        new("student:edit", "编辑学生", "学生管理"),
        new("student:delete", "删除学生", "学生管理"),
        new("student:import", "导入学生", "学生管理"),
        new("student:export", "导出学生", "学生管理"),

        // ===== 老师管理 =====
        new("teacher:view", "查看老师", "老师管理"),
        new("teacher:create", "创建老师", "老师管理"),
        new("teacher:edit", "编辑老师", "老师管理"),
        new("teacher:delete", "删除老师", "老师管理"),

        // ===== 系统设置 =====
        new("system:settings", "系统设置", "系统设置"),

        // ===== ERP =====
        new("erp:customer:view", "查看客户", "基础资料"),
        new("erp:customer:create", "创建客户", "基础资料"),
        new("erp:customer:edit", "编辑客户", "基础资料"),
        new("erp:customer:delete", "删除客户", "基础资料"),
        new("erp:supplier:view", "查看供应商", "基础资料"),
        new("erp:supplier:create", "创建供应商", "基础资料"),
        new("erp:supplier:edit", "编辑供应商", "基础资料"),
        new("erp:supplier:delete", "删除供应商", "基础资料"),
        new("erp:material:view", "查看物料", "基础资料"),
        new("erp:material:create", "创建物料", "基础资料"),
        new("erp:material:edit", "编辑物料", "基础资料"),
        new("erp:material:delete", "删除物料", "基础资料"),
        new("erp:purchase:view", "查看采购", "采购管理"),
        new("erp:purchase:create", "创建采购订单", "采购管理"),
        new("erp:purchase:edit", "维护采购", "采购管理"),
        new("erp:purchase:delete", "删除采购订单", "采购管理"),
        new("erp:sales:view", "查看销售", "销售管理"),
        new("erp:sales:create", "创建销售订单", "销售管理"),
        new("erp:sales:edit", "维护销售", "销售管理"),
        new("erp:sales:delete", "删除销售订单", "销售管理"),
        new("erp:inventory:view", "查看库存", "库存管理"),
        new("erp:inventory:create", "出入库操作", "库存管理"),
        new("erp:inventory:delete", "删除出入库记录", "库存管理"),
        new("erp:warehouse:view", "查看仓库", "仓库管理"),
        new("erp:warehouse:create", "创建仓库", "仓库管理"),
        new("erp:warehouse:edit", "编辑仓库", "仓库管理"),
        new("erp:warehouse:delete", "删除仓库", "仓库管理"),
        new("erp:location:view", "查看库位", "仓库管理"),
        new("erp:location:create", "创建库位", "仓库管理"),
        new("erp:location:edit", "编辑库位", "仓库管理"),
        new("erp:location:delete", "删除库位", "仓库管理"),
        new("erp:bom:view", "查看 BOM", "BOM 管理"),
        new("erp:bom:create", "创建 BOM", "BOM 管理"),
        new("erp:bom:edit", "编辑 BOM", "BOM 管理"),
        new("erp:bom:delete", "删除 BOM", "BOM 管理"),
        new("erp:report:view", "查看报表分析", "报表分析"),

        // ===== MES =====
        new("mes:workorder:view", "查看生产工单", "生产工单"),
        new("mes:workorder:create", "创建生产工单", "生产工单"),
        new("mes:workorder:edit", "维护生产工单", "生产工单"),
        new("mes:workorder:delete", "删除生产工单", "生产工单"),
        new("mes:equipment:view", "查看设备监控", "设备监控"),
        new("mes:equipment:create", "创建设备", "设备监控"),
        new("mes:equipment:edit", "维护设备", "设备监控"),
        new("mes:equipment:delete", "删除设备", "设备监控"),
        new("mes:trace:view", "查看质量追溯", "质量追溯"),
        new("mes:trace:create", "创建质检记录", "质量追溯"),
        new("mes:trace:edit", "维护质检记录", "质量追溯"),
        new("mes:trace:delete", "删除质检记录", "质量追溯"),
        new("mes:process:view", "查看工序定义", "工序报工"),
        new("mes:process:create", "创建工序", "工序报工"),
        new("mes:process:edit", "编辑工序", "工序报工"),
        new("mes:process:delete", "删除工序", "工序报工"),
        new("mes:workorderprocess:view", "查看工单工序", "工序报工"),
        new("mes:workorderprocess:create", "创建工单工序", "工序报工"),
        new("mes:workorderprocess:edit", "编辑工单工序", "工序报工"),
        new("mes:workorderprocess:delete", "删除工单工序", "工序报工"),
        new("mes:report:view", "查看报工记录", "工序报工"),
        new("mes:report:create", "提交报工", "工序报工"),
        new("mes:report:edit", "编辑报工记录", "工序报工"),
        new("mes:report:delete", "删除报工记录", "工序报工"),
        new("mes:scheduling:view", "查看生产排产", "生产排产"),
        new("mes:scheduling:create", "创建排产计划", "生产排产"),
        new("mes:scheduling:edit", "编辑排产计划", "生产排产"),
        new("mes:scheduling:delete", "删除排产计划", "生产排产"),
        new("mes:check:view", "查看设备点检", "设备点检"),
        new("mes:check:create", "创建点检项目", "设备点检"),
        new("mes:check:edit", "编辑点检项目", "设备点检"),
        new("mes:check:delete", "删除点检项目", "设备点检"),
        new("mes:maintenance:view", "查看保养计划", "设备点检"),
        new("mes:maintenance:create", "创建保养计划", "设备点检"),
        new("mes:maintenance:edit", "编辑保养计划", "设备点检"),
        new("mes:maintenance:delete", "删除保养计划", "设备点检"),
        new("mes:dashboard:view", "查看生产看板", "生产看板"),

        // ===== SCADA =====
        new("scada:realtime:view", "查看实时监控", "实时监控"),
        new("scada:alarm:view", "查看与处理报警", "报警中心"),
        new("scada:alarm:ack", "确认报警", "报警中心"),
        new("scada:alarm:clear", "清除报警", "报警中心"),
        new("scada:alarm:delete", "删除报警", "报警中心"),
        new("scada:history:view", "查看历史曲线", "历史曲线"),
    };

    /// <summary>
    /// 权限分类 → 所属系统编码；未列出的分类归入平台管理
    /// </summary>
    public static readonly Dictionary<string, string> CategorySystemMap = new()
    {
        ["学生管理"] = SystemDefinitions.Erp,
        ["老师管理"] = SystemDefinitions.Erp,
        ["基础资料"] = SystemDefinitions.Erp,
        ["采购管理"] = SystemDefinitions.Erp,
        ["销售管理"] = SystemDefinitions.Erp,
        ["库存管理"] = SystemDefinitions.Erp,
        ["仓库管理"] = SystemDefinitions.Erp,
        ["BOM 管理"] = SystemDefinitions.Erp,
        ["报表分析"] = SystemDefinitions.Erp,
        ["生产工单"] = SystemDefinitions.Mes,
        ["设备监控"] = SystemDefinitions.Mes,
        ["质量追溯"] = SystemDefinitions.Mes,
        ["工序报工"] = SystemDefinitions.Mes,
        ["生产排产"] = SystemDefinitions.Mes,
        ["设备点检"] = SystemDefinitions.Mes,
        ["生产看板"] = SystemDefinitions.Mes,
        ["实时监控"] = SystemDefinitions.Scada,
        ["报警中心"] = SystemDefinitions.Scada,
        ["历史曲线"] = SystemDefinitions.Scada,
    };
}

public record PermissionDefinition(string Name, string DisplayName, string Category);