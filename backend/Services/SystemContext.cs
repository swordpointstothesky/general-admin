namespace GeneralAdmin.Backend.Services;

/// <summary>
/// 当前请求所属的子系统（来自请求头 X-System-Id）
/// </summary>
public interface ISystemContext
{
    int? SystemId { get; }
}

public class SystemContext : ISystemContext
{
    public const string HeaderName = "X-System-Id";

    private readonly IHttpContextAccessor _accessor;

    public SystemContext(IHttpContextAccessor accessor) => _accessor = accessor;

    public int? SystemId
    {
        get
        {
            var raw = _accessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : null;
        }
    }
}
