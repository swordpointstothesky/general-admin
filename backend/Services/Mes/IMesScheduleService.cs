using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 生产排产</summary>
public interface IMesScheduleService
{
    Task<List<MesScheduleDto>> GetSchedulesAsync();
    Task<MesScheduleDto> CreateScheduleAsync(MesScheduleRequest request);
    Task<bool> UpdateScheduleAsync(int id, MesScheduleRequest request);
    Task<bool> DeleteScheduleAsync(int id);
}
