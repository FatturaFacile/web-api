// <copyright file="YearEndClosingStageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class YearEndClosingStageTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(1, "period_lock")]
    [InlineData(2, "net_result")]
    [InlineData(3, "closing")]
    [InlineData(4, "opening")]
    public void NewStage_TakesTheKeyOfItsNumber(int number, string key)
    {
        var yearId = Guid.NewGuid();
        var journalId = Guid.NewGuid();
        var user = Guid.NewGuid();

        var stage = new YearEndClosingStage(yearId, "statutory", number, journalId, /*lang=json,strict*/ "{\"lines\":2}", user, Instant);

        Assert.Equal((yearId, "statutory", number, key), (stage.FiscalYearId, stage.LedgerType, stage.Stage, stage.StageKey));
        Assert.Equal((journalId, /*lang=json,strict*/ "{\"lines\":2}", user, Instant), (stage.JournalEntryId, stage.SummaryJson, stage.ExecutedBy, stage.ExecutedAt));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void NewStage_RejectsANumberOutsideOneToFour(int number) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new YearEndClosingStage(Guid.NewGuid(), "statutory", number, journalEntryId: null, summaryJson: null, Guid.NewGuid(), Instant));

    [Fact]
    public void NewStage_RejectsABlankLedgerType() =>
        Assert.Throws<ArgumentException>(() => new YearEndClosingStage(Guid.NewGuid(), " ", 1, journalEntryId: null, summaryJson: null, Guid.NewGuid(), Instant));

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var stage = new YearEndClosingStage(Guid.NewGuid(), "tax", 1, journalEntryId: null, summaryJson: null, Guid.NewGuid(), Instant);
        var tenant = Guid.NewGuid();

        stage.AssignTenant(tenant);

        Assert.Equal(tenant, stage.TenantId);
        Assert.Null(stage.JournalEntryId);
        Assert.Null(stage.SummaryJson);
    }
}
