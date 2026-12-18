using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Common;

/// <summary>
/// 系统同步器：把 SystemDefinitions 同步到数据库（配置驱动，增改自动生效）
/// </summary>
public static class SystemSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var definitions = SystemDefinitions.All;
        var existing = await db.AppSystems.ToListAsync();

        var added = 0;
        var updated = 0;

        foreach (var def in definitions)
        {
            var system = existing.FirstOrDefault(s => s.Code == def.Code);
            if (system == null)
            {
                db.AppSystems.Add(new AppSystem
                {
                    Code = def.Code,
                    Name = def.Name,
                    Description = def.Description,
                    Icon = def.Icon,
                    SortOrder = def.SortOrder,
                    HomePath = def.HomePath,
                    IsActive = true,
                });
                added++;
            }
            else if (system.Name != def.Name || system.Description != def.Description ||
                     system.Icon != def.Icon || system.SortOrder != def.SortOrder ||
                     system.HomePath != def.HomePath)
            {
                system.Name = def.Name;
                system.Description = def.Description;
                system.Icon = def.Icon;
                system.SortOrder = def.SortOrder;
                system.HomePath = def.HomePath;
                updated++;
            }
        }

        if (added > 0 || updated > 0)
        {
            await db.SaveChangesAsync();
            Console.WriteLine($"✅ 系统同步完成：新增 {added} 个，更新 {updated} 个");
        }

        // 历史数据补齐：字典与操作日志默认归属平台管理，实现真正的按系统隔离
        var platformId = await db.AppSystems
            .Where(s => s.Code == SystemDefinitions.Platform)
            .Select(s => s.Id)
            .FirstOrDefaultAsync();

        if (platformId > 0)
        {
            await db.DictTypes.Where(d => d.SystemId == null)
                .ExecuteUpdateAsync(s => s.SetProperty(d => d.SystemId, platformId));
            await db.OperationLogs.Where(l => l.SystemId == null)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.SystemId, platformId));
        }
    }

    /// <summary>读取编码 → Id 映射</summary>
    public static async Task<Dictionary<string, int>> GetSystemIdMapAsync(AppDbContext db)
        => await db.AppSystems.AsNoTracking().ToDictionaryAsync(s => s.Code, s => s.Id);
}
