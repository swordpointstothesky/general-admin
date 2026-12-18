using GeneralAdmin.Backend.DTOs;

namespace GeneralAdmin.Backend.Services;

public interface ISystemService
{
    /// <summary>当前用户可访问的子系统列表</summary>
    Task<List<SystemDto>> GetMySystemsAsync(int userId);

    /// <summary>全部启用的子系统（全局角色使用）</summary>
    Task<List<SystemDto>> GetAllAsync();
}
