using GeneralAdmin.Backend.DTOs.Erp;

namespace GeneralAdmin.Backend.Services.Erp;

/// <summary>ERP 报表分析</summary>
public interface IErpReportService
{
    Task<ErpReportDto> GetReportAsync();
}
