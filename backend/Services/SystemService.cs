using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs;
using GeneralAdmin.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services;

public class SystemService : ISystemService
{
    private readonly AppDbContext _context;

    public SystemService(AppDbContext context) => _context = context;

    public async Task<List<SystemDto>> GetMySystemsAsync(int userId)
    {
        var roles = await _context.UserRoles.AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => new { ur.Role.SystemId })
            .ToListAsync();

        var all = await GetAllAsync();

        // 拥有全局角色（SystemId 为空，如 Admin）的用户可访问全部系统
        if (roles.Any(r => r.SystemId == null))
            return all;

        var allowed = roles
            .Where(r => r.SystemId.HasValue)
            .Select(r => r.SystemId!.Value)
            .ToHashSet();

        return all.Where(s => allowed.Contains(s.Id)).ToList();
    }

    public async Task<List<SystemDto>> GetAllAsync()
    {
        return await _context.AppSystems.AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Id)
            .Select(MapExpr())
            .ToListAsync();
    }

    private static System.Linq.Expressions.Expression<Func<AppSystem, SystemDto>> MapExpr()
        => s => new SystemDto
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            Description = s.Description,
            Icon = s.Icon,
            HomePath = s.HomePath,
            SortOrder = s.SortOrder,
            IsActive = s.IsActive
        };
}
