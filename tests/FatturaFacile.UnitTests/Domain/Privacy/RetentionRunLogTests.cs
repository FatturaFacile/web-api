// <copyright file="RetentionRunLogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class RetentionRunLogTests
{
    [Fact]
    public void Complete_SumsTheDetailsAndStoresTheTotals()
    {
        var started = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);
        var log = new RetentionRunLog(started, dryRun: true);

        log.Complete(started.AddSeconds(5), purged: 2, anonymized: 3, [new RetentionRunDetail("A", 10, 5, 0), new RetentionRunDetail("B", 4, 0, 4)]);

        Assert.True(log.DryRun);
        Assert.Equal((14, 2, 3, 4), (log.EvaluatedCount, log.PurgedCount, log.AnonymizedCount, log.StatutorySkippedCount));
        Assert.Equal(2, log.Details.Count);
        Assert.Equal(started.AddSeconds(5), log.FinishedAt);
        Assert.Equal(started, log.StartedAt);
    }

    [Fact]
    public void Complete_ReplacesThePreviousDetails_AndRefusesNull()
    {
        var log = new RetentionRunLog(DateTime.UtcNow, dryRun: false);
        log.Complete(DateTime.UtcNow, 0, 0, [new RetentionRunDetail("A", 1, 0, 0)]);

        log.Complete(DateTime.UtcNow, 0, 0, []);

        Assert.Empty(log.Details);
        Assert.Throws<ArgumentNullException>(() => log.Complete(DateTime.UtcNow, 0, 0, null!));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var log = new RetentionRunLog(DateTime.UtcNow, dryRun: false);
        var tenant = Guid.NewGuid();

        log.AssignTenant(tenant);

        Assert.Equal(tenant, log.TenantId);
    }
}
