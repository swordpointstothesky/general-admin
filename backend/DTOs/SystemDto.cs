namespace GeneralAdmin.Backend.DTOs;

public class SystemDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string HomePath { get; set; } = "/dashboard";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}
