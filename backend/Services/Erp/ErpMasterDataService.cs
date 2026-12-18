using GeneralAdmin.Backend.Data;
using GeneralAdmin.Backend.DTOs.Erp;
using GeneralAdmin.Backend.Models.Erp;
using Microsoft.EntityFrameworkCore;

namespace GeneralAdmin.Backend.Services.Erp;

public class ErpMasterDataService : IErpMasterDataService
{
    private readonly AppDbContext _context;

    public ErpMasterDataService(AppDbContext context)
    {
        _context = context;
    }

    // ==================== 客户 ====================
    public async Task<List<ErpCustomerDto>> GetCustomersAsync()
    {
        return await _context.ErpCustomers
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpCustomerDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Contact = x.Contact,
                Phone = x.Phone,
                Address = x.Address,
                Remark = x.Remark,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpCustomerDto> CreateCustomerAsync(ErpCustomerRequest request)
    {
        var entity = new ErpCustomer
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Contact = request.Contact,
            Phone = request.Phone,
            Address = request.Address,
            Remark = request.Remark,
            IsActive = request.IsActive,
        };
        _context.ErpCustomers.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateCustomerAsync(int id, ErpCustomerRequest request)
    {
        var entity = await _context.ErpCustomers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.Contact = request.Contact;
        entity.Phone = request.Phone;
        entity.Address = request.Address;
        entity.Remark = request.Remark;
        entity.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var entity = await _context.ErpCustomers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.ErpCustomers.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 供应商 ====================
    public async Task<List<ErpSupplierDto>> GetSuppliersAsync()
    {
        return await _context.ErpSuppliers
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpSupplierDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Contact = x.Contact,
                Phone = x.Phone,
                Address = x.Address,
                Remark = x.Remark,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpSupplierDto> CreateSupplierAsync(ErpSupplierRequest request)
    {
        var entity = new ErpSupplier
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Contact = request.Contact,
            Phone = request.Phone,
            Address = request.Address,
            Remark = request.Remark,
            IsActive = request.IsActive,
        };
        _context.ErpSuppliers.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateSupplierAsync(int id, ErpSupplierRequest request)
    {
        var entity = await _context.ErpSuppliers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.Contact = request.Contact;
        entity.Phone = request.Phone;
        entity.Address = request.Address;
        entity.Remark = request.Remark;
        entity.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        var entity = await _context.ErpSuppliers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.ErpSuppliers.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ==================== 物料 ====================
    public async Task<List<ErpMaterialDto>> GetMaterialsAsync()
    {
        return await _context.ErpMaterials
            .OrderByDescending(x => x.Id)
            .Select(x => new ErpMaterialDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Spec = x.Spec,
                Unit = x.Unit,
                Category = x.Category,
                Price = x.Price,
                StockQty = x.StockQty,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime,
            })
            .ToListAsync();
    }

    public async Task<ErpMaterialDto> CreateMaterialAsync(ErpMaterialRequest request)
    {
        var entity = new ErpMaterial
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Spec = request.Spec,
            Unit = request.Unit.Trim(),
            Category = request.Category,
            Price = request.Price,
            StockQty = request.StockQty,
            IsActive = request.IsActive,
        };
        _context.ErpMaterials.Add(entity);
        await _context.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> UpdateMaterialAsync(int id, ErpMaterialRequest request)
    {
        var entity = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.Spec = request.Spec;
        entity.Unit = request.Unit.Trim();
        entity.Category = request.Category;
        entity.Price = request.Price;
        entity.StockQty = request.StockQty;
        entity.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteMaterialAsync(int id)
    {
        var entity = await _context.ErpMaterials.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        _context.ErpMaterials.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ErpCustomerDto ToDto(ErpCustomer x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Contact = x.Contact,
        Phone = x.Phone,
        Address = x.Address,
        Remark = x.Remark,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };

    private static ErpSupplierDto ToDto(ErpSupplier x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Contact = x.Contact,
        Phone = x.Phone,
        Address = x.Address,
        Remark = x.Remark,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };

    private static ErpMaterialDto ToDto(ErpMaterial x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Spec = x.Spec,
        Unit = x.Unit,
        Category = x.Category,
        Price = x.Price,
        StockQty = x.StockQty,
        IsActive = x.IsActive,
        CreateTime = x.CreateTime,
    };
}
