using GeneralAdmin.Backend.Common;
using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.Filters;
using GeneralAdmin.Backend.Hubs;
using GeneralAdmin.Backend.Models;
using GeneralAdmin.Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Scrutor;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========== 1. Controllers（带全局过滤器） ==========
builder.Services.AddControllers(options =>
{
    options.Filters.Add<OperationLogFilter>();
    options.Filters.Add<ValidationFilter>();
});

// ========== 2. 授权策略 ==========
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Permission", policy =>
        policy.Requirements.Add(new PermissionRequirement("")));
});

builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

// ========== 3. 数据库 ==========
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ========== 4. JWT 认证 ==========
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// ========== 5. ✅ Service 自动注册（Scrutor） ==========
builder.Services.Scan(scan => scan
    .FromAssembliesOf(typeof(AppDbContext))
    .AddClasses(classes => classes
        .Where(t => t.Name.EndsWith("Service") && !t.IsAbstract))
    .AsMatchingInterface()
    .WithScopedLifetime());

// ========== 6. 手动注册（不走约定的服务） ==========
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISystemContext, SystemContext>();
builder.Services.AddScoped<OperationLogFilter>();

// ========== 7. 注册 OpenAPI 文档生成服务 ==========
builder.Services.AddEndpointsApiExplorer();
// 注册 OpenAPI 文档生成服务，并添加 JWT 安全方案转换器
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

// ===== SignalR =====
builder.Services.AddSignalR();

// ========== 8. CORS ==========
// ===== CORS（必须指定 Origin + AllowCredentials） =====
// ===== 配置 CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        // 允许所有本机端口（Vite 端口被占用时会自动递增），生产环境只允许线上域名
        policy.SetIsOriginAllowed(origin =>
            {
                if (origin == "https://general-admin-sigma.vercel.app") return true;
                return Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                    && (uri.Host == "localhost" || uri.Host == "127.0.0.1");
            })
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // SignalR 需要这个配置来传递认证信息
    });
});

// 关闭默认的 ModelState 自动响应（避免和我们的过滤器冲突）
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();

// ========== 种子数据 ==========
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // 1. 初始化角色
    if (!db.Roles.Any())
    {
        db.Roles.AddRange(
            new Role { Name = "Admin", Description = "系统管理员，拥有所有权限" },
            new Role { Name = "User", Description = "普通用户，只有查看权限" }
        );
        db.SaveChanges();
    }

    // 2. 初始化权限
    if (!db.Permissions.Any())
    {
        db.Permissions.AddRange(
            new Permission { Name = "dashboard:view", DisplayName = "查看仪表盘", Category = "仪表盘" },
            new Permission { Name = "user:view", DisplayName = "查看用户", Category = "用户管理" },
            new Permission { Name = "user:create", DisplayName = "创建用户", Category = "用户管理" },
            new Permission { Name = "user:edit", DisplayName = "编辑用户", Category = "用户管理" },
            new Permission { Name = "user:delete", DisplayName = "删除用户", Category = "用户管理" },
            new Permission { Name = "role:view", DisplayName = "查看角色", Category = "角色管理" },
            new Permission { Name = "role:create", DisplayName = "创建角色", Category = "角色管理" },
            new Permission { Name = "role:edit", DisplayName = "编辑角色", Category = "角色管理" },
            new Permission { Name = "role:delete", DisplayName = "删除角色", Category = "角色管理" }
        );
        db.SaveChanges();
    }

    // ✅ 系统 / 权限 / 菜单同步（程序启动时自动执行）
    await SystemSeeder.SeedAsync(db);
    await PermissionSeeder.SeedAsync(db);
    await MenuSeeder.SeedAsync(db);

    // 3. Admin 角色拥有所有权限
    var adminRole = db.Roles.First(r => r.Name == "Admin");
    if (!db.RolePermissions.Any(rp => rp.RoleId == adminRole.Id))
    {
        var allPerms = db.Permissions.ToList();
        foreach (var perm in allPerms)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
        }
        db.SaveChanges();
    }

    // 4. Admin 角色拥有所有菜单
    if (!db.RoleMenus.Any(rm => rm.RoleId == adminRole.Id))
    {
        var allMenus = db.Menus.ToList();
        foreach (var menu in allMenus)
        {
            db.RoleMenus.Add(new RoleMenu { RoleId = adminRole.Id, MenuId = menu.Id });
        }
        db.SaveChanges();
    }

    // 5. 创建 admin 用户
    if (!db.Users.Any(u => u.Username == "admin"))
    {
        var adminUser = new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Email = "admin@example.com",
            IsActive = true
        };
        db.Users.Add(adminUser);
        db.SaveChanges();

        db.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
        db.SaveChanges();
    }

    Console.WriteLine("✅ 种子数据初始化完成");
}

// ========== 中间件 在开发环境中启用 OpenAPI 和 Scalar UI ==========
if (app.Environment.IsDevelopment())
{
    // 提供 OpenAPI JSON 文档，默认路径为 /openapi/v1.json
    app.MapOpenApi();

    // 映射 Scalar UI，默认访问路径为 /scalar/v1
    app.MapScalarApiReference();
}

// ⚠️ 关键顺序：CORS → 静态文件 → 认证 → 授权 → 路由
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

// 路由映射（放最后）
app.MapGet("/api/hello", () => new { Message = "Hello from .NET 10!", Timestamp = DateTime.Now });
app.MapHub<ChatHub>("/hubs/chat");
app.MapControllers();

app.Run();