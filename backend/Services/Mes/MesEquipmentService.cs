using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesEquipmentService : IMesEquipmentService
{
    private readonly AppDbContext _context;

    public MesEquipmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MesEquipmentDto>> GetEquipmentsAsync()
    {
        return await _context.MesEquipments
            .OrderByDescending(x => x.Id)
            .Select(x => new MesEquipmentDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ProductionLine = x.ProductionLine,
                Status = x.Status,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesEquipmentDto> CreateEquipmentAsync(MesEquipmentRequest request)
    {
        var entity = new MesEquipment
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            ProductionLine = request.ProductionLine,
            Status = request.Status ?? "stopped",
            Remark = request.Remark,
        };
        _context.MesEquipments.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateEquipmentAsync(int id, MesEquipmentRequest request)
    {
        var entity = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.ProductionLine = request.ProductionLine;
        entity.Status = request.Status ?? entity.Status;
        entity.Remark = request.Remark;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEquipmentAsync(int id)
    {
        var entity = await _context.MesEquipments.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesEquipments.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static MesEquipmentDto ToDto(MesEquipment x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        ProductionLine = x.ProductionLine,
        Status = x.Status,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
