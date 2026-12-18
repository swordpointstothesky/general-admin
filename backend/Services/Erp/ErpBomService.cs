using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpBomService : IErpBomService
{
    private readonly AppDbContext _context;

    public ErpBomService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ErpBomDto>> GetBomsAsync()
    {
        var boms = await _context.ErpBoms
            .Include(x => x.Items)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
        return boms.Select(ToDto).ToList();
    }

    public async Task<ErpBomDto> CreateBomAsync(ErpBomRequest request)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行组成物料");

        var product = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == request.ProductMaterialId)
            ?? throw new InvalidOperationException("产出物料不存在");

        var items = await BuildItemsAsync(request.Items);
        var entity = new ErpBom
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            ProductMaterialId = product.Id,
            ProductName = product.Name,
            Version = string.IsNullOrWhiteSpace(request.Version) ? "V1.0" : request.Version.Trim(),
            Remark = request.Remark,
            IsActive = request.IsActive,
            Items = items,
        };
        _context.ErpBoms.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateBomAsync(int id, ErpBomRequest request)
    {
        var entity = await _context.ErpBoms
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        if (request.Items.Count == 0)
            throw new InvalidOperationException("至少添加一行组成物料");

        var product = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == request.ProductMaterialId)
            ?? throw new InvalidOperationException("产出物料不存在");

        var items = await BuildItemsAsync(request.Items);

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.ProductMaterialId = product.Id;
        entity.ProductName = product.Name;
        entity.Version = string.IsNullOrWhiteSpace(request.Version) ? "V1.0" : request.Version.Trim();
        entity.Remark = request.Remark;
        entity.IsActive = request.IsActive;

        _context.ErpBomItems.RemoveRange(entity.Items);
        entity.Items = items;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBomAsync(int id)
    {
        var entity = await _context.ErpBoms
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.ErpBoms.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<List<ErpBomItem>> BuildItemsAsync(List<ErpBomItemRequest> requestItems)
    {
        var result = new List<ErpBomItem>();
        foreach (var item in requestItems)
        {
            var material = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == item.MaterialId)
                ?? throw new InvalidOperationException("存在无效的物料，请重新选择");

            result.Add(new ErpBomItem
            {
                MaterialId = material.Id,
                MaterialName = material.Name,
                Quantity = item.Quantity,
                Unit = string.IsNullOrWhiteSpace(item.Unit) ? material.Unit : item.Unit.Trim(),
            });
        }
        return result;
    }

    private static ErpBomDto ToDto(ErpBom x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        ProductMaterialId = x.ProductMaterialId,
        ProductName = x.ProductName,
        Version = x.Version,
        Remark = x.Remark,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
        Items = x.Items.OrderBy(i => i.Id).Select(i => new ErpBomItemDto
        {
            Id = i.Id,
            MaterialId = i.MaterialId,
            MaterialName = i.MaterialName,
            Quantity = i.Quantity,
            Unit = i.Unit,
        }).ToList(),
    };
}
