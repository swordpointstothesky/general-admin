using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP BOM 管理</summary>
public interface IErpBomService
{
    Task<List<ErpBomDto>> GetBomsAsync();
    Task<ErpBomDto> CreateBomAsync(ErpBomRequest request);
    Task<bool> UpdateBomAsync(int id, ErpBomRequest request);
    Task<bool> DeleteBomAsync(int id);
}
