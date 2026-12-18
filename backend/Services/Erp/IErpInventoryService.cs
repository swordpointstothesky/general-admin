using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 出入库与库存</summary>
public interface IErpInventoryService
{
    Task<List<ErpStockRecordDto>> GetStockRecordsAsync();
    Task<ErpStockRecordDto> CreateStockRecordAsync(ErpStockRecordRequest request);
    Task<bool> DeleteStockRecordAsync(int id);

    /// <summary>更新物料库存并写入出入库流水（调用方负责 SaveChanges 与事务）</summary>
    Task<ErpStockRecord> ApplyStockAsync(
        int materialId, string type, decimal quantity, string? remark, bool allowNegative = false,
        int? warehouseId = null, string? warehouseName = null,
        int? locationId = null, string? locationName = null);
}
