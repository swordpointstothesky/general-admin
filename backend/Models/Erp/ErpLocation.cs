namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 库位（隶属于仓库）</summary>
public class ErpLocation : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
