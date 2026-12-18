using GeneralAdmin.Backend.DTOs.Scada;

namespace GeneralAdmin.Backend.Services.Scada;

/// <summary>SCADA 实时监控</summary>
public interface IScadaRealtimeService
{
    /// <summary>实时监控总览（按需为 MES 设备生成监测点并模拟采集）</summary>
    Task<ScadaOverviewDto> GetOverviewAsync();

    Task<List<ScadaPointDto>> GetPointsAsync();
}
