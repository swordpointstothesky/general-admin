namespace GeneralAdmin.Backend.Models;

/// <summary>
/// 按系统隔离的业务实体：新增时自动写入当前系统，查询时自动过滤
/// </summary>
public interface ISystemScoped
{
    int? SystemId { get; set; }
}
