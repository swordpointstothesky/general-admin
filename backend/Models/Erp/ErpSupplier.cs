namespace GeneralAdmin.Backend.Models.Erp;

/// <summary>ERP 供应商</summary>
public class ErpSupplier : ISystemScoped
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
