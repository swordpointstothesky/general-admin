using System.ComponentModel.DataAnnotations;

namespace GeneralAdmin.Backend.Models;

/// <summary>
/// Student
/// </summary>
public class Student : ISystemScoped
{
    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 所属子系统
    /// </summary>
    public int? SystemId { get; set; }
    /// <summary>
    /// Name
    /// </summary>
    public string? Name { get; set; } = string.Empty;
    /// <summary>
    /// Gender
    /// </summary>
    public string? Gender { get; set; } = string.Empty;
    /// <summary>
    /// Age
    /// </summary>
    public int Age { get; set; }
    /// <summary>
    /// Grade
    /// </summary>
    public string? Grade { get; set; } = string.Empty;
    /// <summary>
    /// ClassName
    /// </summary>
    public string? ClassName { get; set; } = string.Empty;
    /// <summary>
    /// CreateTime
    /// </summary>
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    // ✅ 新增
    public DateOnly? EnrollDate { get; set; }
    public string? Photo { get; set; }
}