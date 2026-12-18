using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 设备点检与保养</summary>
public interface IMesCheckService
{
    // 点检项目
    Task<List<MesCheckItemDto>> GetCheckItemsAsync();
    Task<MesCheckItemDto> CreateCheckItemAsync(MesCheckItemRequest request);
    Task<bool> UpdateCheckItemAsync(int id, MesCheckItemRequest request);
    Task<bool> DeleteCheckItemAsync(int id);

    // 点检记录
    Task<List<MesCheckRecordDto>> GetCheckRecordsAsync();
    Task<MesCheckRecordDto> CreateCheckRecordAsync(MesCheckRecordRequest request);
    Task<bool> UpdateCheckRecordAsync(int id, MesCheckRecordRequest request);
    Task<bool> DeleteCheckRecordAsync(int id);

    // 保养计划
    Task<List<MesMaintenancePlanDto>> GetMaintenancePlansAsync();
    Task<MesMaintenancePlanDto> CreateMaintenancePlanAsync(MesMaintenancePlanRequest request);
    Task<bool> UpdateMaintenancePlanAsync(int id, MesMaintenancePlanRequest request);
    Task<bool> DeleteMaintenancePlanAsync(int id);
    Task<bool> CompleteMaintenanceAsync(int id);
}
