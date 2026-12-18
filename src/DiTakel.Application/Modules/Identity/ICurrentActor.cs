namespace DiTakel.Application.Modules.Identity;

public interface ICurrentActor
{
    long UserId { get; }
    string Role { get; }
    long? DealerId { get; }
    long RequireDealerId();
}
