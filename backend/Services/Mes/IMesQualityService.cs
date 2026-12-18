using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 质量追溯</summary>
public interface IMesQualityService
{
    Task<List<MesQualityRecordDto>> GetQualityRecordsAsync();
    Task<MesQualityRecordDto> CreateQualityRecordAsync(MesQualityRecordRequest request);
    Task<bool> UpdateQualityRecordAsync(int id, MesQualityRecordRequest request);
    Task<bool> DeleteQualityRecordAsync(int id);
}
