using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 工序定义与工单工序</summary>
public interface IMesProcessService
{
    // 工序定义
    Task<List<MesProcessDto>> GetProcessesAsync();
    Task<MesProcessDto> CreateProcessAsync(MesProcessRequest request);
    Task<bool> UpdateProcessAsync(int id, MesProcessRequest request);
    Task<bool> DeleteProcessAsync(int id);

    // 工单工序
    Task<List<MesWorkOrderProcessDto>> GetWorkOrderProcessesAsync();
    Task<MesWorkOrderProcessDto> CreateWorkOrderProcessAsync(MesWorkOrderProcessRequest request);
    Task<bool> UpdateWorkOrderProcessAsync(int id, MesWorkOrderProcessRequest request);
    Task<bool> DeleteWorkOrderProcessAsync(int id);
}
