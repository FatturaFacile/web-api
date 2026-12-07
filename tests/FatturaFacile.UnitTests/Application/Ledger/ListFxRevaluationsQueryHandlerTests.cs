// <copyright file="ListFxRevaluationsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListFxRevaluationsQueryHandlerTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    private readonly InMemoryRepository<FxRevaluation> _revaluations = new();

    public ListFxRevaluationsQueryHandlerTests()
    {
        _revaluations.Items.Add(Revaluation(YearEnd, FxRevaluationSides.Receivable, "USD"));
        _revaluations.Items.Add(Revaluation(new DateOnly(2026, 6, 30), FxRevaluationSides.Receivable, "GBP"));
        _revaluations.Items.Add(Revaluation(YearEnd, FxRevaluationSides.Payable, "USD"));
    }

    [Fact]
    public async Task Handle_ListsTheNewestDateFirstThenBySideAndCurrency()
    {
        var result = await Handler().Handle(new ListFxRevaluationsQuery(GridRequest.Default, RevaluationDate: null), CancellationToken.None);

        Assert.Equal(
            [("2026-12-31", "payable", "USD"), ("2026-12-31", "receivable", "USD"), ("2026-06-30", "receivable", "GBP")],
            result.Page!.Items.Select(r => (r.RevaluationDate, r.Side, r.Currency)));
        Assert.Equal(3, result.Page.Total);
    }

    [Fact]
    public async Task Handle_FiltersByTheRevaluationDate()
    {
        var result = await Handler().Handle(new ListFxRevaluationsQuery(GridRequest.Default, YearEnd), CancellationToken.None);

        Assert.Equal(2, result.Page!.Items.Count);
        Assert.All(result.Page.Items, r => Assert.Equal("2026-12-31", r.RevaluationDate));
    }

    [Fact]
    public async Task Handle_PagesWithTheGrid()
    {
        var result = await Handler().Handle(new ListFxRevaluationsQuery(new GridRequest(page: 2, perPage: 2), RevaluationDate: null), CancellationToken.None);

        Assert.Equal("GBP", Assert.Single(result.Page!.Items).Currency);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static FxRevaluation Revaluation(DateOnly date, string side, string currency) =>
        new(date, side, currency, Guid.NewGuid(), 1.25m, 1000m, 900m, 800m, -100m, 1);

    private ListFxRevaluationsQueryHandler Handler() => new(_revaluations, new GridQuery(new FakeQueryExecutor()));
}
