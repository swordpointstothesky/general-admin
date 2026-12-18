using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 采购订单</summary>
public interface IErpPurchaseService
{
    Task<List<ErpPurchaseOrderDto>> GetPurchaseOrdersAsync();
    Task<ErpPurchaseOrderDto> CreatePurchaseOrderAsync(ErpPurchaseOrderRequest request);
    Task<bool> UpdatePurchaseOrderAsync(int id, ErpPurchaseOrderRequest request);
    Task<bool> ChangePurchaseStatusAsync(int id, string status);
    Task<bool> DeletePurchaseOrderAsync(int id);
}
