using System.Collections.Concurrent;
using System.Security.Cryptography;
using DiTakel.Contracts.V1.Auth;

namespace DiTakel.Web.Security;

public sealed class SessionTicketVault
{
    private const int Capacity = 1000;
    private readonly object _gate = new();
    private readonly ConcurrentDictionary<string, Ticket> _tickets = new(StringComparer.Ordinal);

    public string CreatePreAuth(string bindingToken)
    {
        lock (_gate)
        {
            Prune();
            if (_tickets.Count >= Capacity) throw new InvalidOperationException("Local session capacity reached.");
            var now = DateTimeOffset.UtcNow;
            return Add(new Ticket(bindingToken, null, null, now, now.AddMinutes(10)));
        }
    }
    public string? RotateToAuthenticated(string reference, AuthSession session)
    {
        lock (_gate)
        {
            if (!_tickets.TryRemove(reference, out var old)) return null;
            Prune();
            if (_tickets.Count >= Capacity) return null;
            return Add(new Ticket("", session.AccessToken, session.Actor, DateTimeOffset.UtcNow, session.ExpiresUtc));
        }
    }
    public Ticket? Get(string reference)
    {
        if (!_tickets.TryGetValue(reference, out var ticket)) return null;
        var now = DateTimeOffset.UtcNow;
        if (ticket.AbsoluteExpiry <= now || ticket.LastSeenUtc <= now.AddMinutes(-30)) { _tickets.TryRemove(reference, out _); return null; }
        var touched = ticket with { LastSeenUtc = now };
        _tickets.TryUpdate(reference, touched, ticket);
        return touched;
    }
    public void Remove(string reference) => _tickets.TryRemove(reference, out _);
    private string Add(Ticket ticket)
    {
        var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        _tickets[key] = ticket; return key;
    }
    private void Prune()
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var pair in _tickets)
            if (pair.Value.AbsoluteExpiry <= now || pair.Value.LastSeenUtc <= now.AddHours(-8)) _tickets.TryRemove(pair.Key, out _);
    }
    public sealed record Ticket(string BindingToken, string? AccessToken, Actor? Actor, DateTimeOffset LastSeenUtc, DateTimeOffset AbsoluteExpiry);
}
