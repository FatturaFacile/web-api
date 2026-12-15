// <copyright file="LedgerReportReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerReportReaderTests
{
    private static readonly ReportFilter Statutory = ReportFilter.From(null, null, null, null);

    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task MovementsAsync_CountsPostedAndReversedJournalsOfTheBookByAccountCode()
    {
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 100m);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 11), [new Leg(_harness.Cash, Debit: 50m), new Leg(_harness.Sales, Credit: 50m)], status: JournalStatuses.Reversed);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Cash, Debit: 7m), new Leg(_harness.Sales, Credit: 7m)], status: JournalStatuses.Draft);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Cash, Debit: 8m), new Leg(_harness.Sales, Credit: 8m)], status: JournalStatuses.PendingApproval);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Cash, Debit: 9m), new Leg(_harness.Sales, Credit: 9m)], ledger: JournalTypes.TaxLedger);

        var result = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Equal(["1100", "4000"], result.Select(m => m.AccountCode));
        Assert.Equal((150m, 0m), (result[0].Debit, result[0].Credit));
        Assert.Equal((0m, 150m), (result[1].Debit, result[1].Credit));
        Assert.Equal(("Account 1100", "asset"), (result[0].AccountName, result[0].AccountType));
    }

    [Fact]
    public async Task MovementsAsync_ReadsTheRequestedBook()
    {
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Cash, Debit: 9m), new Leg(_harness.Sales, Credit: 9m)], ledger: JournalTypes.TaxLedger);

        var tax = await _harness.Reader.MovementsAsync(null, null, ReportFilter.From("tax", null, null, null), excludeClosing: false, CancellationToken.None);
        var statutory = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Equal(2, tax.Count);
        Assert.Empty(statutory);
    }

    [Fact]
    public async Task MovementsAsync_NeverCountsOpeningJournals()
    {
        var legs = new[] { new Leg(_harness.Cash, Debit: 5m), new Leg(_harness.Capital, Credit: 5m) };
        _ = _harness.AddEntry(new DateOnly(2026, 1, 1), legs, journalType: JournalTypes.Opening);
        _ = _harness.AddEntry(new DateOnly(2026, 1, 1), legs, sourceType: JournalTypes.OpeningBalanceSource);

        Assert.Empty(await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None));
    }

    [Fact]
    public async Task MovementsAsync_LeavesClosingJournalsOutOnlyWhenAsked()
    {
        var legs = new[] { new Leg(_harness.Sales, Debit: 5m), new Leg(_harness.Capital, Credit: 5m) };
        _ = _harness.AddEntry(new DateOnly(2026, 12, 31), legs, journalType: JournalTypes.Closing);
        _ = _harness.AddEntry(new DateOnly(2026, 12, 31), legs, sourceType: JournalTypes.YearEndClosingSource);

        var excluded = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: true, CancellationToken.None);
        var included = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Empty(excluded);
        Assert.Equal(10m, included.Single(m => string.Equals(m.AccountCode, "4000", StringComparison.Ordinal)).Debit);
    }

    [Fact]
    public async Task MovementsAsync_AppliesTheDateBoundsInclusively()
    {
        _ = _harness.AddPair(new DateOnly(2026, 3, 9), _harness.Cash, _harness.Sales, 1m);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 10m);
        _ = _harness.AddPair(new DateOnly(2026, 3, 20), _harness.Cash, _harness.Sales, 100m);
        _ = _harness.AddPair(new DateOnly(2026, 3, 21), _harness.Cash, _harness.Sales, 1000m);

        var window = await _harness.Reader.MovementsAsync(new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 20), Statutory, excludeClosing: false, CancellationToken.None);
        var upTo = await _harness.Reader.MovementsAsync(null, new DateOnly(2026, 3, 9), Statutory, excludeClosing: false, CancellationToken.None);
        var from = await _harness.Reader.MovementsAsync(new DateOnly(2026, 3, 21), null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Equal(110m, window.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
        Assert.Equal(1m, upTo.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
        Assert.Equal(1000m, from.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
    }

    [Fact]
    public async Task MovementsAsync_FiltersByCostCenterProfitCenterAndProject()
    {
        var (cost, profit, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 10m, CostCenterId: cost), new Leg(_harness.Sales, Credit: 10m, CostCenterId: cost)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 20m, ProfitCenterId: profit), new Leg(_harness.Sales, Credit: 20m, ProfitCenterId: profit)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 40m, ProjectId: project), new Leg(_harness.Sales, Credit: 40m, ProjectId: project)]);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 80m);

        var byCost = await _harness.Reader.MovementsAsync(null, null, ReportFilter.From(null, cost, null, null), excludeClosing: false, CancellationToken.None);
        var byProfit = await _harness.Reader.MovementsAsync(null, null, ReportFilter.From(null, null, profit, null), excludeClosing: false, CancellationToken.None);
        var byProject = await _harness.Reader.MovementsAsync(null, null, ReportFilter.From(null, null, null, project), excludeClosing: false, CancellationToken.None);
        var all = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Equal(10m, byCost.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
        Assert.Equal(20m, byProfit.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
        Assert.Equal(40m, byProject.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
        Assert.Equal(150m, all.Single(m => string.Equals(m.AccountCode, "1100", StringComparison.Ordinal)).Debit);
    }

    [Fact]
    public async Task MovementsAsync_PrefersTheAmountInTheAccountingCurrency()
    {
        _ = _harness.AddEntry(
            new DateOnly(2026, 3, 10),
            [new Leg(_harness.Cash, Debit: 100m, FunctionalDebit: 90m), new Leg(_harness.Sales, Credit: 100m, FunctionalCredit: 90m)]);

        var result = await _harness.Reader.MovementsAsync(null, null, Statutory, excludeClosing: false, CancellationToken.None);

        Assert.Equal((90m, 90m), (result[0].Debit, result[1].Credit));
    }

    [Fact]
    public async Task MovementsAsync_RejectsANullFilter() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reader.MovementsAsync(null, null, null!, excludeClosing: false, CancellationToken.None));

    [Fact]
    public async Task LinesAsync_ListsTheLinesOfAnAccountInOrderWithTheDescriptionFallback()
    {
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Cash, Debit: 3m, Description: "Third"), new Leg(_harness.Sales, Credit: 3m)], description: "Entry C");
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Sales, Credit: 1m), new Leg(_harness.Cash, Debit: 1m, Description: "Legacy")], description: "Entry A");

        // Rows written before the description became mandatory can still hold a blank text: the domain constructor refuses it now.
        var legacy = _harness.Journals.Lines.Items.Single(l => string.Equals(l.Description, "Legacy", StringComparison.Ordinal));
        typeof(JournalLine).GetField("<Description>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(legacy, " ");

        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 2m, Description: "Second"), new Leg(_harness.Sales, Credit: 2m)], description: "Entry B");
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 5m), new Leg(_harness.Sales, Credit: 5m)], status: JournalStatuses.Draft);

        var lines = await _harness.Reader.LinesAsync(_harness.Cash.Id, new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 12), Statutory, CancellationToken.None);

        Assert.Equal(["Entry A", "Second", "Third"], lines.Select(l => l.Description));
        Assert.Equal([1m, 2m, 3m], lines.Select(l => l.Debit));
        Assert.All(lines, l => Assert.Equal(0m, l.Credit));
        Assert.Equal(["JE-0002", "JE-0003", "JE-0001"], lines.Select(l => l.EntryNumber));
    }

    [Fact]
    public async Task LinesAsync_StaysInsideTheRangeAndTheFilter()
    {
        var cost = Guid.NewGuid();
        _ = _harness.AddPair(new DateOnly(2026, 3, 9), _harness.Cash, _harness.Sales, 1m);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 2m, CostCenterId: cost), new Leg(_harness.Sales, Credit: 2m)]);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 4m);

        var lines = await _harness.Reader.LinesAsync(_harness.Cash.Id, new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 10), ReportFilter.From(null, cost, null, null), CancellationToken.None);

        Assert.Equal(2m, Assert.Single(lines).Debit);
    }

    [Fact]
    public async Task LinesAsync_RejectsANullFilter() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reader.LinesAsync(_harness.Cash.Id, DateOnly.MinValue, DateOnly.MaxValue, null!, CancellationToken.None));

    [Theory]
    [InlineData(ReportDimensions.CostCenter)]
    [InlineData(ReportDimensions.ProfitCenter)]
    [InlineData(ReportDimensions.Project)]
    public async Task DimensionMovementsAsync_SumsTheIncomeStatementAccountsByDimensionValue(string dimension)
    {
        var (first, second) = (Guid.NewGuid(), Guid.NewGuid());
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), [Tag(new Leg(_harness.Cash, Debit: 100m), dimension, first), Tag(new Leg(_harness.Sales, Credit: 100m), dimension, first)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 11), [Tag(new Leg(_harness.Expense, Debit: 30m), dimension, first), Tag(new Leg(_harness.Cash, Credit: 30m), dimension, first)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 11), [Tag(new Leg(_harness.Expense, Debit: 5m), dimension, second), Tag(new Leg(_harness.Cash, Credit: 5m), null, null)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 12), [new Leg(_harness.Expense, Debit: 1000m), new Leg(_harness.Cash, Credit: 1000m)]);

        var result = await _harness.Reader.DimensionMovementsAsync(dimension, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.Equal(100m, result.Single(m => m.DimensionId == first && string.Equals(m.AccountType, "revenue", StringComparison.Ordinal)).Credit);
        Assert.Equal(30m, result.Single(m => m.DimensionId == first && string.Equals(m.AccountType, "expense", StringComparison.Ordinal)).Debit);
        Assert.Equal(5m, result.Single(m => m.DimensionId == second).Debit);
    }

    [Fact]
    public async Task DimensionMovementsAsync_ReadsTheStatutoryBookWithoutClosingJournalsInsideTheRange()
    {
        var cost = Guid.NewGuid();
        var legs = new[] { new Leg(_harness.Expense, Debit: 10m, CostCenterId: cost), new Leg(_harness.Cash, Credit: 10m, CostCenterId: cost) };
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), legs, ledger: JournalTypes.TaxLedger);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 10), legs, journalType: JournalTypes.Closing);
        _ = _harness.AddEntry(new DateOnly(2026, 4, 10), legs);

        var result = await _harness.Reader.DimensionMovementsAsync(ReportDimensions.CostCenter, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task DimensionMovementsAsync_RejectsANullDimension() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reader.DimensionMovementsAsync(null!, DateOnly.MinValue, DateOnly.MaxValue, CancellationToken.None));

    private static Leg Tag(Leg leg, string? dimension, Guid? id) => dimension switch
    {
        ReportDimensions.CostCenter => leg with { CostCenterId = id },
        ReportDimensions.ProfitCenter => leg with { ProfitCenterId = id },
        ReportDimensions.Project => leg with { ProjectId = id },
        _ => leg,
    };
}
