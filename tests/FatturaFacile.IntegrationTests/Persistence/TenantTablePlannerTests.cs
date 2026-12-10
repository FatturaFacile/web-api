// <copyright file="TenantTablePlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.TenantBackups;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The tables a tenant backup contains, worked out from the database model.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TenantTablePlannerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void Plan_HoldsTheTenantTables_AndLeavesOutIdentityAuditAndSecrets()
    {
        var plans = Plan();

        var contacts = Assert.Single(plans, p => string.Equals(p.Name, "contacts", StringComparison.Ordinal));
        Assert.Equal("tenant_id", contacts.TenantColumn);
        Assert.Equal("\"tenant_id\" = @tenant", contacts.Predicate);
        Assert.Contains(contacts.Columns, c => string.Equals(c.Name, "id", StringComparison.Ordinal));
        Assert.Equal(plans.Count, plans.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.DoesNotContain(plans, p => TenantTablePlanner.ExcludedTables.Contains(p.Name));
        Assert.DoesNotContain(plans, p => p.Name.StartsWith("audit_", StringComparison.Ordinal));
        string[] secrets = ["password", "password_hash", "token", "remember_token", "credentials"];
        Assert.DoesNotContain(plans, p => p.Columns.Any(c => secrets.Contains(c.Name, StringComparer.Ordinal)));
        Assert.All(plans, p => Assert.Contains("@tenant", p.Predicate, StringComparison.Ordinal));
    }

    [Fact]
    public void Plan_CoversTheTablesOfTheWholeModel()
    {
        var plans = Plan();
        var position = plans.Select((p, i) => (p.Name, i)).ToDictionary(x => x.Name, x => x.i, StringComparer.Ordinal);

        Assert.True(position.Count > 100);
    }

    [Fact]
    public void Quote_DoublesTheQuotes()
    {
        Assert.Equal("\"a\"\"b\"", TenantTablePlanner.Quote("a\"b"));
        _ = Assert.Throws<ArgumentNullException>(() => TenantTablePlanner.Quote(null!));
        _ = Assert.Throws<ArgumentNullException>(() => TenantTablePlanner.Build(null!));
    }

    private IReadOnlyList<TenantTablePlan> Plan()
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return TenantTablePlanner.Build(context.Model.GetRelationalModel());
    }
}
