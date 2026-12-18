using Microsoft.EntityFrameworkCore;
using GeneralAdmin.Backend.Models;
using GeneralAdmin.Backend.Models.Erp;
using GeneralAdmin.Backend.Models.Mes;
using GeneralAdmin.Backend.Models.Scada;
using GeneralAdmin.Backend.Services;

namespace GeneralAdmin.Backend.Data;

public class AppDbContext : DbContext
{
    private readonly int? _currentSystemId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ISystemContext? systemContext = null)
        : base(options)
    {
        _currentSystemId = systemContext?.SystemId;
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<AppSystem> AppSystems { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<RoleMenu> RoleMenus { get; set; }
    public DbSet<OperationLog> OperationLogs { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<DictType> DictTypes { get; set; }
    public DbSet<DictItem> DictItems { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMember> ConversationMembers { get; set; }
    public DbSet<Message> Messages { get; set; }

    // ===== ERP =====
    public DbSet<ErpCustomer> ErpCustomers { get; set; }
    public DbSet<ErpSupplier> ErpSuppliers { get; set; }
    public DbSet<ErpMaterial> ErpMaterials { get; set; }
    public DbSet<ErpPurchaseOrder> ErpPurchaseOrders { get; set; }
    public DbSet<ErpPurchaseOrderItem> ErpPurchaseOrderItems { get; set; }
    public DbSet<ErpSalesOrder> ErpSalesOrders { get; set; }
    public DbSet<ErpSalesOrderItem> ErpSalesOrderItems { get; set; }
    public DbSet<ErpStockRecord> ErpStockRecords { get; set; }
    public DbSet<ErpWarehouse> ErpWarehouses { get; set; }
    public DbSet<ErpLocation> ErpLocations { get; set; }
    public DbSet<ErpBom> ErpBoms { get; set; }
    public DbSet<ErpBomItem> ErpBomItems { get; set; }

    // ===== MES =====
    public DbSet<MesWorkOrder> MesWorkOrders { get; set; }
    public DbSet<MesEquipment> MesEquipments { get; set; }
    public DbSet<MesQualityRecord> MesQualityRecords { get; set; }
    public DbSet<MesProcess> MesProcesses { get; set; }
    public DbSet<MesWorkOrderProcess> MesWorkOrderProcesses { get; set; }
    public DbSet<MesReport> MesReports { get; set; }
    public DbSet<MesSchedule> MesSchedules { get; set; }
    public DbSet<MesCheckItem> MesCheckItems { get; set; }
    public DbSet<MesCheckRecord> MesCheckRecords { get; set; }
    public DbSet<MesMaintenancePlan> MesMaintenancePlans { get; set; }

    // ===== SCADA =====
    public DbSet<ScadaPoint> ScadaPoints { get; set; }
    public DbSet<ScadaAlarm> ScadaAlarms { get; set; }
    public DbSet<ScadaHistory> ScadaHistorys { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 用户-角色多对多
        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        // 角色-权限多对多
        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);

        // 索引优化
        modelBuilder.Entity<Permission>().HasIndex(p => p.Name).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();

        // 菜单自引用（父子关系）
        // SQL Server 不支持自引用外键级联删除（多重级联路径），由 MenuService 手动级联删除子孙
        modelBuilder.Entity<Menu>()
            .HasOne(m => m.Parent)
            .WithMany(m => m.Children)
            .HasForeignKey(m => m.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Role-Menu 多对多
        modelBuilder.Entity<RoleMenu>()
            .HasKey(rm => new { rm.RoleId, rm.MenuId });

        modelBuilder.Entity<RoleMenu>()
            .HasOne(rm => rm.Role)
            .WithMany(r => r.RoleMenus)
            .HasForeignKey(rm => rm.RoleId);

        modelBuilder.Entity<RoleMenu>()
            .HasOne(rm => rm.Menu)
            .WithMany(m => m.RoleMenus)
            .HasForeignKey(rm => rm.MenuId);

        // 字典类型 → 字典项（一对多，级联删除）
        modelBuilder.Entity<DictItem>()
            .HasOne(i => i.DictType)
            .WithMany(t => t.Items)
            .HasForeignKey(i => i.DictTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // 字典类型 → 菜单（多对一，菜单删除时字典变通用）
        modelBuilder.Entity<DictType>()
            .HasOne(t => t.Menu)
            .WithMany()
            .HasForeignKey(t => t.MenuId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Notification>()
    .HasOne(n => n.User)
    .WithMany()
    .HasForeignKey(n => n.UserId)
    .OnDelete(DeleteBehavior.Cascade);

        // ===== 子系统 =====
        modelBuilder.Entity<AppSystem>().HasIndex(s => s.Code).IsUnique();

        modelBuilder.Entity<Menu>()
            .HasOne(m => m.System)
            .WithMany()
            .HasForeignKey(m => m.SystemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Role>()
            .HasOne(r => r.System)
            .WithMany()
            .HasForeignKey(r => r.SystemId)
            .OnDelete(DeleteBehavior.Restrict);

        // ===== 业务数据按系统隔离 =====
        // 无系统上下文（启动种子、登录等）不过滤；历史数据 SystemId 为空时各系统可见
        modelBuilder.Entity<Student>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<Teacher>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<Notification>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<DictType>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        // 字典项跟随所属字典类型过滤
        modelBuilder.Entity<DictItem>()
            .HasQueryFilter(e => _currentSystemId == null
                || e.DictType.SystemId == null
                || e.DictType.SystemId == _currentSystemId);
        modelBuilder.Entity<OperationLog>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);

        // ===== ERP/MES 业务数据按系统隔离 =====
        modelBuilder.Entity<ErpCustomer>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpSupplier>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpMaterial>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpPurchaseOrder>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpSalesOrder>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpStockRecord>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpPurchaseOrderItem>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpSalesOrderItem>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpWarehouse>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpLocation>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpBom>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ErpBomItem>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesWorkOrder>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesEquipment>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesQualityRecord>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesProcess>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesWorkOrderProcess>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesReport>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesSchedule>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesCheckItem>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesCheckRecord>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<MesMaintenancePlan>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ScadaPoint>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ScadaAlarm>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);
        modelBuilder.Entity<ScadaHistory>()
            .HasQueryFilter(e => _currentSystemId == null || e.SystemId == null || e.SystemId == _currentSystemId);

        // 订单头 → 明细（级联删除）
        modelBuilder.Entity<ErpPurchaseOrder>()
            .HasMany(e => e.Items)
            .WithOne(e => e.Order)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ErpSalesOrder>()
            .HasMany(e => e.Items)
            .WithOne(e => e.Order)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ErpBom>()
            .HasMany(e => e.Items)
            .WithOne(e => e.Bom)
            .HasForeignKey(e => e.BomId)
            .OnDelete(DeleteBehavior.Cascade);

        // 物料编码唯一性由业务层校验（SystemId 可空，不适合建唯一索引）

        // 金额/数量精度
        modelBuilder.Entity<ErpMaterial>().Property(e => e.Price).HasPrecision(18, 2);
        modelBuilder.Entity<ErpMaterial>().Property(e => e.StockQty).HasPrecision(18, 4);
        modelBuilder.Entity<ErpPurchaseOrder>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<ErpPurchaseOrderItem>().Property(e => e.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<ErpPurchaseOrderItem>().Property(e => e.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<ErpPurchaseOrderItem>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<ErpSalesOrder>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<ErpSalesOrderItem>().Property(e => e.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<ErpSalesOrderItem>().Property(e => e.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<ErpSalesOrderItem>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<ErpBomItem>().Property(e => e.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<ErpStockRecord>().Property(e => e.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<ErpStockRecord>().Property(e => e.BeforeQty).HasPrecision(18, 4);
        modelBuilder.Entity<ErpStockRecord>().Property(e => e.AfterQty).HasPrecision(18, 4);

        // SCADA 数值精度
        modelBuilder.Entity<ScadaPoint>().Property(e => e.MinValue).HasPrecision(18, 4);
        modelBuilder.Entity<ScadaPoint>().Property(e => e.MaxValue).HasPrecision(18, 4);
        modelBuilder.Entity<ScadaPoint>().Property(e => e.CurrentValue).HasPrecision(18, 4);
        modelBuilder.Entity<ScadaHistory>().Property(e => e.Value).HasPrecision(18, 4);
    }

    public override int SaveChanges()
    {
        ApplySystemScope();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplySystemScope();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>新增的按系统隔离实体自动写入当前系统</summary>
    private void ApplySystemScope()
    {
        if (_currentSystemId is not int systemId) return;

        foreach (var entry in ChangeTracker.Entries<ISystemScoped>())
        {
            if (entry.State == EntityState.Added && entry.Entity.SystemId == null)
                entry.Entity.SystemId = systemId;
        }
    }
}