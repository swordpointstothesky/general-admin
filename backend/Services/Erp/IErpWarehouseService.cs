using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 仓库与库位</summary>
public interface IErpWarehouseService
{
    // 仓库
    Task<List<ErpWarehouseDto>> GetWarehousesAsync();
    Task<ErpWarehouseDto> CreateWarehouseAsync(ErpWarehouseRequest request);
    Task<bool> UpdateWarehouseAsync(int id, ErpWarehouseRequest request);
    Task<bool> DeleteWarehouseAsync(int id);

    // 库位
    Task<List<ErpLocationDto>> GetLocationsAsync();
    Task<ErpLocationDto> CreateLocationAsync(ErpLocationRequest request);
    Task<bool> UpdateLocationAsync(int id, ErpLocationRequest request);
    Task<bool> DeleteLocationAsync(int id);
}
