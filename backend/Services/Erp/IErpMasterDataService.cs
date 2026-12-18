using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 基础资料：客户、供应商、物料</summary>
public interface IErpMasterDataService
{
    // 客户
    Task<List<ErpCustomerDto>> GetCustomersAsync();
    Task<ErpCustomerDto> CreateCustomerAsync(ErpCustomerRequest request);
    Task<bool> UpdateCustomerAsync(int id, ErpCustomerRequest request);
    Task<bool> DeleteCustomerAsync(int id);

    // 供应商
    Task<List<ErpSupplierDto>> GetSuppliersAsync();
    Task<ErpSupplierDto> CreateSupplierAsync(ErpSupplierRequest request);
    Task<bool> UpdateSupplierAsync(int id, ErpSupplierRequest request);
    Task<bool> DeleteSupplierAsync(int id);

    // 物料
    Task<List<ErpMaterialDto>> GetMaterialsAsync();
    Task<ErpMaterialDto> CreateMaterialAsync(ErpMaterialRequest request);
    Task<bool> UpdateMaterialAsync(int id, ErpMaterialRequest request);
    Task<bool> DeleteMaterialAsync(int id);
}
