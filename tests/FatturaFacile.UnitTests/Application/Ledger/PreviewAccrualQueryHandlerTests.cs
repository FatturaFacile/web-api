// <copyright file="PreviewAccrualQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewAccrualQueryHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_InfersTheTypeAndSplitsTheAmountAtTheEndOfTheCurrentYear()
    {
        var result = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal((AccrualTypes.DeferredRevenue, "2026-12-31", "2027-01-01"), (result.AccrualType, result.CutoffDate, result.ReversalDate));
        Assert.Equal(("1200.00", "610.00", "590.00"), (result.TotalAmount, result.RecognizedAmount, result.TransitoryAmount));
        Assert.Equal((120, 61, 59), (result.TotalDays, result.PeriodDays, result.TransitoryDays));
    }

    [Fact]
    public async Task Handle_TheTypeOfTheRequestWinsOverTheInferredOne()
    {
        var result = await Handler().Handle(Query() with { AccrualType = AccrualTypes.PrepaidExpense, Direction = null }, CancellationToken.None);

        Assert.Equal(AccrualTypes.PrepaidExpense, result.AccrualType);
    }

    [Fact]
    public async Task Handle_UsesTheCutoffOfTheRequest()
    {
        var result = await Handler().Handle(Query() with { CutoffDate = new DateOnly(2026, 11, 30) }, CancellationToken.None);

        Assert.Equal(("2026-11-30", "2026-12-01"), (result.CutoffDate, result.ReversalDate));
    }

    [Fact]
    public async Task Handle_ACutoffBeforeTheFiscalYearStartsTheWindowOnTheFirstDayOfItsYear()
    {
        var result = await Handler().Handle(Query() with { CutoffDate = new DateOnly(2025, 6, 30), AccrualType = AccrualTypes.AccruedRevenue }, CancellationToken.None);

        Assert.Equal(("2025-06-30", 0), (result.CutoffDate, result.PeriodDays));
    }

    [Fact]
    public async Task Handle_UsesTheFiscalYearOfTheRequest()
    {
        var result = await Handler().Handle(Query() with { FiscalYearId = _harness.Journals.Year.Id }, CancellationToken.None);

        Assert.Equal("2026-12-31", result.CutoffDate);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Query() with { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UsesTheYearOfTheRequest()
    {
        var result = await Handler().Handle(Query() with { Year = 2030 }, CancellationToken.None);

        Assert.Equal("2030-12-31", result.CutoffDate);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static PreviewAccrualQuery Query() => new()
    {
        TotalAmount = 1200m,
        CompetenceStartDate = new DateOnly(2026, 11, 1),
        CompetenceEndDate = new DateOnly(2027, 2, 28),
        Direction = "revenue",
        DocumentDate = new DateOnly(2026, 11, 15),
    };

    private PreviewAccrualQueryHandler Handler() => new(_harness.Schedule);
}
