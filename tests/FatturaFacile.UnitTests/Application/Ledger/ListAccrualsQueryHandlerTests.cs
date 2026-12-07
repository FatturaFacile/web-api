// <copyright file="ListAccrualsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListAccrualsQueryHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheNewestCutoffFirstWithTheStatusOfTheEntry()
    {
        await AddAccrualsAsync();

        var result = await Handler().Handle(new ListAccrualsQuery(GridRequest.Default, AccrualType: null, CutoffDate: null), CancellationToken.None);

        Assert.Equal(["2026-12-31", "2026-11-30", "2026-10-31"], result.Page!.Items.Select(a => a.CutoffDate));
        Assert.Equal(JournalStatuses.Posted, result.Page.Items[0].JournalStatus);
        Assert.Null(result.Page.Items[2].JournalStatus);
        Assert.Equal(3, result.Page.Total);
    }

    [Fact]
    public async Task Handle_FiltersByTypeAndByCutoff()
    {
        await AddAccrualsAsync();

        var byType = await Handler().Handle(new ListAccrualsQuery(GridRequest.Default, AccrualTypes.AccruedExpense, CutoffDate: null), CancellationToken.None);
        var byCutoff = await Handler().Handle(new ListAccrualsQuery(GridRequest.Default, AccrualType: string.Empty, new DateOnly(2026, 11, 30)), CancellationToken.None);

        Assert.Equal("2026-11-30", Assert.Single(byType.Page!.Items).CutoffDate);
        Assert.Equal(AccrualTypes.AccruedExpense, Assert.Single(byCutoff.Page!.Items).AccrualType);
    }

    [Fact]
    public async Task Handle_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        await AddAccrualsAsync();

        var page = await Handler().Handle(new ListAccrualsQuery(new GridRequest(page: 2, perPage: 2), AccrualType: null, CutoffDate: null), CancellationToken.None);
        var values = await Handler().Handle(new ListAccrualsQuery(new GridRequest { ValuesColumn = "accrual_type" }, AccrualType: null, CutoffDate: null), CancellationToken.None);

        Assert.Equal("2026-10-31", Assert.Single(page.Page!.Items).CutoffDate);
        Assert.True(values.IsValues);
        Assert.Equal(2, values.Values!.Values.Count);
    }

    [Fact]
    public async Task Handle_WithoutAccrualsListsNothing()
    {
        var result = await Handler().Handle(new ListAccrualsQuery(GridRequest.Default, AccrualType: null, CutoffDate: null), CancellationToken.None);

        Assert.Empty(result.Page!.Items);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private async Task AddAccrualsAsync()
    {
        _ = await _harness.Service.CreateAsync(_harness.Draft() with { CutoffDate = new DateOnly(2026, 12, 31) }, CancellationToken.None);
        _ = await _harness.Service.CreateAsync(_harness.Draft(AccrualTypes.AccruedExpense) with { CutoffDate = new DateOnly(2026, 11, 30) }, CancellationToken.None);
        var draft = _harness.Draft();
        _harness.Journals.Accruals.Items.Add(new Accrual(draft.AccrualType, "Unposted", 10m, draft.CoverageStart, draft.CoverageEnd, new DateOnly(2026, 10, 31), 120, 59, 5m, draft.IncomeStatementAccountId, draft.BalanceSheetAccountId, new DateOnly(2026, 11, 1)));
    }

    private ListAccrualsQueryHandler Handler() => new(_harness.Journals.Accruals, _harness.Journals.Entries, new GridQuery(new FakeQueryExecutor()));
}
