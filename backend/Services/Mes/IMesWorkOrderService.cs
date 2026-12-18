using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 生产工单</summary>
public interface IMesWorkOrderService
{
    Task<List<MesWorkOrderDto>> GetWorkOrdersAsync();
    Task<MesWorkOrderDto> CreateWorkOrderAsync(MesWorkOrderRequest request);
    Task<bool> UpdateWorkOrderAsync(int id, MesWorkOrderRequest request);
    Task<bool> ChangeWorkOrderStatusAsync(int id, string status);
    Task<bool> DeleteWorkOrderAsync(int id);
}
