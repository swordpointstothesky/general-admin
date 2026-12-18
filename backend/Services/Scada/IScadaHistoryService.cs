using GeneralAdmin.Backend.DTOs.Scada;

namespace GeneralAdmin.Backend.Services.Scada;

/// <summary>SCADA 历史曲线</summary>
public interface IScadaHistoryService
{
    Task<List<ScadaHistoryDto>> GetHistoryAsync(int pointId, int hours);
}
