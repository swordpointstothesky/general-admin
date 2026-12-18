using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 生产看板</summary>
public interface IMesDashboardService
{
    Task<MesDashboardDto> GetDashboardAsync();
}
