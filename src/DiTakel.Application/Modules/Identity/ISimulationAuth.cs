using DiTakel.Contracts.V1.Auth;

namespace DiTakel.Application.Modules.Identity;

public interface ISimulationAuth
{
    Task<OtpResponse> RequestAsync(OtpRequest request, string remoteAddress, CancellationToken cancellationToken);
    Task<AuthSession?> VerifyAsync(OtpVerify request, string remoteAddress, CancellationToken cancellationToken);
    Task<Actor?> GetActorAsync(string accessToken, CancellationToken cancellationToken);
    Task<bool> RevokeAsync(string accessToken, CancellationToken cancellationToken);
}
