using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 销售订单</summary>
public interface IErpSalesService
{
    Task<List<ErpSalesOrderDto>> GetSalesOrdersAsync();
    Task<ErpSalesOrderDto> CreateSalesOrderAsync(ErpSalesOrderRequest request);
    Task<bool> UpdateSalesOrderAsync(int id, ErpSalesOrderRequest request);
    Task<bool> ChangeSalesStatusAsync(int id, string status);
    Task<bool> DeleteSalesOrderAsync(int id);
}
