using System.Security.Claims;
using DiTakel.Application.Modules.Identity;

namespace DiTakel.Api.Security;

public sealed class CurrentActor(IHttpContextAccessor accessor) : ICurrentActor
{
    private ClaimsPrincipal User => accessor.HttpContext?.User ?? throw new UnauthorizedAccessException();
    public long UserId => long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : throw new UnauthorizedAccessException();
    public string Role => User.FindFirstValue(ClaimTypes.Role) ?? throw new UnauthorizedAccessException();
    public long? DealerId => long.TryParse(User.FindFirstValue("dealer_id"), out var id) ? id : null;
    public long RequireDealerId() => Role == "DEALER" && DealerId is long id ? id : throw new UnauthorizedAccessException();
}
