using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.DTOs;

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? SystemId { get; set; }
    public DateTime CreateTime { get; set; }
    public bool IsActive { get; set; }
    public List<PermissionDto> Permissions { get; set; } = new();
}

public class PermissionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Category { get; set; }
}

public class CreateRoleRequest
{
    [Required(ErrorMessage = "角色名称不能为空")]
    [MaxLength(50, ErrorMessage = "角色名称不能超过 50 个字符")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>所属系统，为空时取当前请求的系统</summary>
    public int? SystemId { get; set; }

    public List<int> PermissionIds { get; set; } = new();
}

public class UpdateRoleRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    public int? SystemId { get; set; }
    public List<int> PermissionIds { get; set; } = new();
}

public class AssignRoleRequest
{
    public List<int> RoleIds { get; set; } = new();
}

public class AssignMenuRequest
{
    public List<int> MenuIds { get; set; } = new();
}