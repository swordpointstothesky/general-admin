using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 工序报工</summary>
public interface IMesReportService
{
    Task<List<MesReportDto>> GetReportsAsync();
    Task<MesReportDto> CreateReportAsync(MesReportRequest request);
    Task<bool> UpdateReportAsync(int id, MesReportRequest request);
    Task<bool> DeleteReportAsync(int id);
}
