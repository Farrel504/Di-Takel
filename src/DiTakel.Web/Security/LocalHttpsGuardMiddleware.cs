namespace DiTakel.Web.Security;

public sealed class LocalHttpsGuardMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var host = context.Request.Host.Host;
        var allowedHost = host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
            System.Net.IPAddress.TryParse(host, out var address) && System.Net.IPAddress.IsLoopback(address);
        if (!context.Request.IsHttps || !allowedHost || context.Connection.RemoteIpAddress is not { } remote || !System.Net.IPAddress.IsLoopback(remote))
        { context.Response.StatusCode = StatusCodes.Status404NotFound; return; }
        await next(context);
    }
}
