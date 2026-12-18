using GeneralAdmin.Backend.DTOs.Mes;

namespace GeneralAdmin.Backend.Services.Mes;

/// <summary>MES 设备管理</summary>
public interface IMesEquipmentService
{
    Task<List<MesEquipmentDto>> GetEquipmentsAsync();
    Task<MesEquipmentDto> CreateEquipmentAsync(MesEquipmentRequest request);
    Task<bool> UpdateEquipmentAsync(int id, MesEquipmentRequest request);
    Task<bool> DeleteEquipmentAsync(int id);
}
