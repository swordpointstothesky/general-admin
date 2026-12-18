using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Mes;
using GeneralAdmin.Backend.Models.Mes;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Mes;

public class MesQualityService : IMesQualityService
{
    private readonly AppDbContext _context;

    public MesQualityService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MesQualityRecordDto>> GetQualityRecordsAsync()
    {
        return await _context.MesQualityRecords
            .OrderByDescending(x => x.Id)
            .Select(x => new MesQualityRecordDto
            {
                Id = x.Id,
                WorkOrderNo = x.WorkOrderNo,
                ProductName = x.ProductName,
                InspectQty = x.InspectQty,
                QualifiedQty = x.QualifiedQty,
                DefectQty = x.DefectQty,
                Result = x.Result,
                Inspector = x.Inspector,
                InspectDate = x.InspectDate,
                Remark = x.Remark,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<MesQualityRecordDto> CreateQualityRecordAsync(MesQualityRecordRequest request)
    {
        var entity = new MesQualityRecord
        {
            WorkOrderNo = request.WorkOrderNo.Trim(),
            ProductName = request.ProductName.Trim(),
            InspectQty = request.InspectQty,
            QualifiedQty = request.QualifiedQty,
            DefectQty = request.DefectQty,
            Result = request.Result ?? (request.DefectQty == 0 ? "pass" : "fail"),
            Inspector = request.Inspector,
            InspectDate = request.InspectDate ?? DateTime.Now,
            Remark = request.Remark,
        };
        _context.MesQualityRecords.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateQualityRecordAsync(int id, MesQualityRecordRequest request)
    {
        var entity = await _context.MesQualityRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.WorkOrderNo = request.WorkOrderNo.Trim();
        entity.ProductName = request.ProductName.Trim();
        entity.InspectQty = request.InspectQty;
        entity.QualifiedQty = request.QualifiedQty;
        entity.DefectQty = request.DefectQty;
        entity.Result = request.Result ?? (request.DefectQty == 0 ? "pass" : "fail");
        entity.Inspector = request.Inspector;
        entity.InspectDate = request.InspectDate ?? entity.InspectDate;
        entity.Remark = request.Remark;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteQualityRecordAsync(int id)
    {
        var entity = await _context.MesQualityRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.MesQualityRecords.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static MesQualityRecordDto ToDto(MesQualityRecord x) => new()
    {
        Id = x.Id,
        WorkOrderNo = x.WorkOrderNo,
        ProductName = x.ProductName,
        InspectQty = x.InspectQty,
        QualifiedQty = x.QualifiedQty,
        DefectQty = x.DefectQty,
        Result = x.Result,
        Inspector = x.Inspector,
        InspectDate = x.InspectDate,
        Remark = x.Remark,
        CreateTime = x.CreateTime,
    };
}
