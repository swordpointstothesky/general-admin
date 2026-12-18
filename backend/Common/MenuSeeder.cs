using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Common;

/// <summary>
/// 菜单种子：只补充代码里定义但数据库中缺失的菜单，
/// 不覆盖已存在的菜单，避免重启后把管理端的手动修改/删除还原回去。
/// 同时为历史菜单补齐所属系统（仅当 SystemId 为空时）。
/// </summary>
public static class MenuSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var definitions = MenuDefinitions.All;
        var systemIds = await SystemSeeder.GetSystemIdMapAsync(db);

        int? ResolveSystemId(string? code)
            => !string.IsNullOrEmpty(code) && systemIds.TryGetValue(code, out var id) ? id : null;

        var existing = await db.Menus.ToListAsync();
        var existingPaths = existing.Select(m => m.Path).ToHashSet();

        var added = 0;
        var updated = 0;

        // 先处理顶层菜单（ParentPath == null）
        var topLevel = definitions.Where(d => d.ParentPath == null).ToList();
        foreach (var def in topLevel)
        {
            var systemId = ResolveSystemId(def.SystemCode);
            var menu = existing.FirstOrDefault(m => m.Path == def.Path);

            if (menu == null)
            {
                if (!existingPaths.Add(def.Path)) continue;
                db.Menus.Add(new Menu
                {
                    Name = def.Name,
                    Path = def.Path,
                    Icon = def.Icon,
                    SortOrder = def.SortOrder,
                    SystemId = systemId,
                    IsActive = true,
                });
                added++;
            }
            else if (menu.SystemId != systemId)
            {
                // 归属系统属于结构性配置，始终以代码定义为准
                menu.SystemId = systemId;
                updated++;
            }
        }
        await db.SaveChangesAsync();

        // 重新加载以获取顶层菜单的 Id
        existing = await db.Menus.ToListAsync();
        existingPaths = existing.Select(m => m.Path).ToHashSet();

        // 处理子菜单
        var children = definitions.Where(d => d.ParentPath != null).ToList();
        foreach (var def in children)
        {
            var systemId = ResolveSystemId(def.SystemCode);
            var menu = existing.FirstOrDefault(m => m.Path == def.Path);

            if (menu != null)
            {
                if (menu.SystemId != systemId)
                {
                    menu.SystemId = systemId;
                    updated++;
                }
                continue;
            }

            if (existingPaths.Contains(def.Path)) continue;

            var parent = existing.FirstOrDefault(m => m.Path == def.ParentPath);
            if (parent == null) continue;

            db.Menus.Add(new Menu
            {
                Name = def.Name,
                Path = def.Path,
                Icon = def.Icon,
                SortOrder = def.SortOrder,
                ParentId = parent.Id,
                SystemId = systemId,
                IsActive = true,
            });
            existingPaths.Add(def.Path);
            added++;
        }

        if (added > 0 || updated > 0)
        {
            await db.SaveChangesAsync();
            Console.WriteLine($"✅ 菜单同步完成：新增 {added} 个，更新 {updated} 个");
        }

        // ===== 自动给 Admin 角色分配所有菜单 =====
        var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole != null)
        {
            var allMenuIds = await db.Menus.Select(m => m.Id).ToListAsync();
            var adminMenuIds = await db.RoleMenus
                .Where(rm => rm.RoleId == adminRole.Id)
                .Select(rm => rm.MenuId)
                .ToListAsync();

            var missing = allMenuIds.Except(adminMenuIds).ToList();
            if (missing.Count > 0)
            {
                foreach (var menuId in missing)
                {
                    db.RoleMenus.Add(new RoleMenu
                    {
                        RoleId = adminRole.Id,
                        MenuId = menuId,
                    });
                }
                await db.SaveChangesAsync();
                Console.WriteLine($"✅ 已为 Admin 角色补充 {missing.Count} 个菜单");
            }
        }
    }
}
