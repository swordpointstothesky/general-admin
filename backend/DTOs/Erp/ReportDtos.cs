namespace GeneralAdmin.Backend.DTOs.Erp;

// ==================== 报表 ====================
public class ErpMonthlyStatDto
{
    public string Month { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Count { get; set; }
}

public class ErpTopMaterialDto
{
    public string Name { get; set; } = string.Empty;
    public decimal StockQty { get; set; }
    public decimal Amount { get; set; }
}

public class ErpReportDto
{
    public List<ErpMonthlyStatDto> MonthlyPurchases { get; set; } = new();
    public List<ErpMonthlyStatDto> MonthlySales { get; set; } = new();
    public decimal InventoryTotalQty { get; set; }
    public decimal InventoryTotalAmount { get; set; }
    public int MaterialCount { get; set; }
    public int CustomerCount { get; set; }
    public int SupplierCount { get; set; }
    public List<ErpTopMaterialDto> TopMaterials { get; set; } = new();
}
