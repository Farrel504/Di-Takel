using DiTakel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiTakel.ContractTests;

public sealed class DatabaseMappingTests
{
    [Fact]
    public void SqlServerModelMatchesVersionedSchemaNamesWithoutConnecting()
    {
        var options = new DbContextOptionsBuilder<DiTakelDbContext>()
            .UseSqlServer("Server=localhost;Database=DiTakel_Training;Encrypt=True;TrustServerCertificate=False")
            .Options;
        using var db = new DiTakelDbContext(options);
        var tables = db.Model.GetRelationalModel().Tables.Select(x => $"{x.Schema}.{x.Name}").ToHashSet(StringComparer.Ordinal);
        Assert.Contains("auth.Users", tables);
        Assert.Contains("auth.OtpChallenges", tables);
        Assert.Contains("auth.Sessions", tables);
        Assert.Contains("sales.Orders", tables);
        Assert.Contains("sales.OrderHistory", tables);
        Assert.Contains("logistics.Shipments", tables);
        Assert.Contains("audit.Events", tables);
    }
}
