using GeneralAdmin.Backend.DTOs.Scada;

namespace GeneralAdmin.Backend.Services.Scada;

/// <summary>SCADA 报警中心</summary>
public interface IScadaAlarmService
{
    Task<List<ScadaAlarmDto>> GetAlarmsAsync();
    Task<bool> AcknowledgeAlarmAsync(int id, string? user);
    Task<bool> ClearAlarmAsync(int id, string? user);
    Task<bool> DeleteAlarmAsync(int id);
}
