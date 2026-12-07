// <copyright file="GetAccrualSummaryQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccrualSummaryQueryHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheScheduleOfTheYearWithTheFilters()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28));
        _ = _harness.AddPassiveLine("FT-1", 600m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28));
        var handler = new GetAccrualSummaryQueryHandler(_harness.Schedule);

        var all = await handler.Handle(new GetAccrualSummaryQuery(), CancellationToken.None);
        var filtered = await handler.Handle(new GetAccrualSummaryQuery { AccrualType = AccrualTypes.PrepaidExpense }, CancellationToken.None);

        Assert.Equal(2, all.Items.Count);
        Assert.Equal(AccrualTypes.PrepaidExpense, Assert.Single(filtered.Items).AccrualType);
        Assert.Equal("2026-12-31", all.CutoffDate);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetAccrualSummaryQueryHandler(_harness.Schedule).Handle(null!, CancellationToken.None));
}
