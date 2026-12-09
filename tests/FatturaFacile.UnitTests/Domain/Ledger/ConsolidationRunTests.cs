// <copyright file="ConsolidationRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationRunTests
{
    [Fact]
    public void New_KeepsTheRequiredValuesAndStartsCompleted()
    {
        var group = Guid.NewGuid();
        var period = Guid.NewGuid();

        var run = New(group, period);

        Assert.Equal((group, period, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 2, "EUR", "abc"), (run.GroupId, run.FiscalPeriodId, run.YearStart, run.PeriodStart, run.PeriodEnd, run.Version, run.GroupCurrency, run.InputFingerprint));
        Assert.Equal(ConsolidationVocabulary.StatusCompleted, run.Status);
        Assert.False(run.IsLocked);
        Assert.Null(run.TenantId);
        Assert.Null(run.LockedAt);
        Assert.Null(run.LockedBy);
        Assert.Equal(("[]", "[]", "[]", "[]", "{}", "{}"), (run.MembersSnapshotJson, run.MappingsSnapshotJson, run.RatesJson, run.WarningsJson, run.TotalsJson, run.InputsSnapshotJson));
    }

    [Fact]
    public void New_AcceptsAOneDayPeriod() =>
        Assert.Equal(new DateOnly(2026, 3, 1), new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 1), 1, "EUR", "abc").PeriodEnd);

    [Fact]
    public void New_RejectsAPeriodThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 1), 1, "EUR", "abc"));

    [Fact]
    public void New_RejectsAVersionBelowOne() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 0, "EUR", "abc"));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void New_RejectsABlankCurrency(string currency) =>
        Assert.Throws<ArgumentException>(() => new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 1, currency, "abc"));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void New_RejectsABlankFingerprint(string fingerprint) =>
        Assert.Throws<ArgumentException>(() => new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 1, "EUR", fingerprint));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var run = New();
        var tenant = Guid.NewGuid();

        run.AssignTenant(tenant);

        Assert.Equal(tenant, run.TenantId);
    }

    [Fact]
    public void Snapshot_KeepsTheJsonOfEverySnapshot()
    {
        var run = New();

        run.Snapshot("[1]", "[2]", "[3]", "[4]", /*lang=json,strict*/ "{\"a\":1}", /*lang=json,strict*/ "{\"b\":2}");

        Assert.Equal(("[1]", "[2]", "[3]", "[4]", /*lang=json,strict*/ "{\"a\":1}", /*lang=json,strict*/ "{\"b\":2}"), (run.MembersSnapshotJson, run.MappingsSnapshotJson, run.RatesJson, run.WarningsJson, run.TotalsJson, run.InputsSnapshotJson));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Snapshot_RejectsABlankJson(int index)
    {
        var run = New();
        var values = new[] { "[]", "[]", "[]", "[]", "{}", "{}" };
        values[index] = " ";

        Assert.Throws<ArgumentException>(() => run.Snapshot(values[0], values[1], values[2], values[3], values[4], values[5]));
    }

    [Fact]
    public void Lock_StampsTheMomentAndTheUser()
    {
        var run = New();
        var at = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc);
        var user = Guid.NewGuid();

        run.Lock(at, user);

        Assert.True(run.IsLocked);
        Assert.Equal(ConsolidationVocabulary.StatusLocked, run.Status);
        Assert.Equal((at, user), (run.LockedAt, run.LockedBy));
    }

    [Fact]
    public void Lock_RefusesARunThatIsLockedAlready()
    {
        var run = New();
        run.Lock(DateTime.UtcNow, by: null);

        Assert.Throws<InvalidOperationException>(() => run.Lock(DateTime.UtcNow, by: null));
    }

    private static ConsolidationRun New(Guid? group = null, Guid? period = null) =>
        new(group ?? Guid.NewGuid(), period ?? Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 2, "EUR", "abc");
}
