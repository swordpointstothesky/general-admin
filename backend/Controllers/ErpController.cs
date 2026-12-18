using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Services.Erp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GeneralAdmin.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/erp")]
public class ErpController : ControllerBase
{
    private readonly IErpMasterDataService _masterData;
    private readonly IErpWarehouseService _warehouse;
    private readonly IErpInventoryService _inventory;
    private readonly IErpPurchaseService _purchase;
    private readonly IErpSalesService _sales;
    private readonly IErpBomService _bom;
    private readonly IErpReportService _report;

    public ErpController(
        IErpMasterDataService masterData,
        IErpWarehouseService warehouse,
        IErpInventoryService inventory,
        IErpPurchaseService purchase,
        IErpSalesService sales,
        IErpBomService bom,
        IErpReportService report)
    {
        _masterData = masterData;
        _warehouse = warehouse;
        _inventory = inventory;
        _purchase = purchase;
        _sales = sales;
        _bom = bom;
        _report = report;
    }

    // ==================== 客户 ====================
    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomers() => Ok(await _masterData.GetCustomersAsync());

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer([FromBody] ErpCustomerRequest request)
        => Ok(await _masterData.CreateCustomerAsync(request));

    [HttpPut("customers/{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] ErpCustomerRequest request)
        => await _masterData.UpdateCustomerAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("customers/{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
        => await _masterData.DeleteCustomerAsync(id) ? NoContent() : NotFound();

    // ==================== 供应商 ====================
    [HttpGet("suppliers")]
    public async Task<IActionResult> GetSuppliers() => Ok(await _masterData.GetSuppliersAsync());

    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier([FromBody] ErpSupplierRequest request)
        => Ok(await _masterData.CreateSupplierAsync(request));

    [HttpPut("suppliers/{id}")]
    public async Task<IActionResult> UpdateSupplier(int id, [FromBody] ErpSupplierRequest request)
        => await _masterData.UpdateSupplierAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("suppliers/{id}")]
    public async Task<IActionResult> DeleteSupplier(int id)
        => await _masterData.DeleteSupplierAsync(id) ? NoContent() : NotFound();

    // ==================== 物料 ====================
    [HttpGet("materials")]
    public async Task<IActionResult> GetMaterials() => Ok(await _masterData.GetMaterialsAsync());

    [HttpPost("materials")]
    public async Task<IActionResult> CreateMaterial([FromBody] ErpMaterialRequest request)
        => Ok(await _masterData.CreateMaterialAsync(request));

    [HttpPut("materials/{id}")]
    public async Task<IActionResult> UpdateMaterial(int id, [FromBody] ErpMaterialRequest request)
        => await _masterData.UpdateMaterialAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("materials/{id}")]
    public async Task<IActionResult> DeleteMaterial(int id)
        => await _masterData.DeleteMaterialAsync(id) ? NoContent() : NotFound();

    // ==================== 采购订单 ====================
    [HttpGet("purchase-orders")]
    public async Task<IActionResult> GetPurchaseOrders() => Ok(await _purchase.GetPurchaseOrdersAsync());

    [HttpPost("purchase-orders")]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] ErpPurchaseOrderRequest request)
    {
        try { return Ok(await _purchase.CreatePurchaseOrderAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("purchase-orders/{id}")]
    public async Task<IActionResult> UpdatePurchaseOrder(int id, [FromBody] ErpPurchaseOrderRequest request)
    {
        try { return await _purchase.UpdatePurchaseOrderAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("purchase-orders/{id}/status")]
    public async Task<IActionResult> ChangePurchaseStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        try
        {
            return await _purchase.ChangePurchaseStatusAsync(id, request.Status) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("purchase-orders/{id}")]
    public async Task<IActionResult> DeletePurchaseOrder(int id)
        => await _purchase.DeletePurchaseOrderAsync(id) ? NoContent() : NotFound();

    // ==================== 销售订单 ====================
    [HttpGet("sales-orders")]
    public async Task<IActionResult> GetSalesOrders() => Ok(await _sales.GetSalesOrdersAsync());

    [HttpPost("sales-orders")]
    public async Task<IActionResult> CreateSalesOrder([FromBody] ErpSalesOrderRequest request)
    {
        try { return Ok(await _sales.CreateSalesOrderAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("sales-orders/{id}")]
    public async Task<IActionResult> UpdateSalesOrder(int id, [FromBody] ErpSalesOrderRequest request)
    {
        try { return await _sales.UpdateSalesOrderAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("sales-orders/{id}/status")]
    public async Task<IActionResult> ChangeSalesStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        try
        {
            return await _sales.ChangeSalesStatusAsync(id, request.Status) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("sales-orders/{id}")]
    public async Task<IActionResult> DeleteSalesOrder(int id)
        => await _sales.DeleteSalesOrderAsync(id) ? NoContent() : NotFound();

    // ==================== 出入库 ====================
    [HttpGet("stock-records")]
    public async Task<IActionResult> GetStockRecords() => Ok(await _inventory.GetStockRecordsAsync());

    [HttpPost("stock-records")]
    public async Task<IActionResult> CreateStockRecord([FromBody] ErpStockRecordRequest request)
    {
        try { return Ok(await _inventory.CreateStockRecordAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("stock-records/{id}")]
    public async Task<IActionResult> DeleteStockRecord(int id)
        => await _inventory.DeleteStockRecordAsync(id) ? NoContent() : NotFound();

    // ==================== 仓库 ====================
    [HttpGet("warehouses")]
    public async Task<IActionResult> GetWarehouses() => Ok(await _warehouse.GetWarehousesAsync());

    [HttpPost("warehouses")]
    public async Task<IActionResult> CreateWarehouse([FromBody] ErpWarehouseRequest request)
        => Ok(await _warehouse.CreateWarehouseAsync(request));

    [HttpPut("warehouses/{id}")]
    public async Task<IActionResult> UpdateWarehouse(int id, [FromBody] ErpWarehouseRequest request)
        => await _warehouse.UpdateWarehouseAsync(id, request) ? NoContent() : NotFound();

    [HttpDelete("warehouses/{id}")]
    public async Task<IActionResult> DeleteWarehouse(int id)
    {
        try { return await _warehouse.DeleteWarehouseAsync(id) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    // ==================== 库位 ====================
    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations() => Ok(await _warehouse.GetLocationsAsync());

    [HttpPost("locations")]
    public async Task<IActionResult> CreateLocation([FromBody] ErpLocationRequest request)
    {
        try { return Ok(await _warehouse.CreateLocationAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("locations/{id}")]
    public async Task<IActionResult> UpdateLocation(int id, [FromBody] ErpLocationRequest request)
    {
        try { return await _warehouse.UpdateLocationAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("locations/{id}")]
    public async Task<IActionResult> DeleteLocation(int id)
        => await _warehouse.DeleteLocationAsync(id) ? NoContent() : NotFound();

    // ==================== BOM ====================
    [HttpGet("boms")]
    public async Task<IActionResult> GetBoms() => Ok(await _bom.GetBomsAsync());

    [HttpPost("boms")]
    public async Task<IActionResult> CreateBom([FromBody] ErpBomRequest request)
    {
        try { return Ok(await _bom.CreateBomAsync(request)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("boms/{id}")]
    public async Task<IActionResult> UpdateBom(int id, [FromBody] ErpBomRequest request)
    {
        try { return await _bom.UpdateBomAsync(id, request) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("boms/{id}")]
    public async Task<IActionResult> DeleteBom(int id)
        => await _bom.DeleteBomAsync(id) ? NoContent() : NotFound();

    // ==================== 报表 ====================
    [HttpGet("reports/summary")]
    public async Task<IActionResult> GetReport() => Ok(await _report.GetReportAsync());
}

public class ChangeStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
