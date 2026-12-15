// <copyright file="CloseFiscalYearCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CloseFiscalYearCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ClosesTheYearAndShowsTheRunWithFourDecimals()
    {
        var year = _harness.AddCalendarYear(closed: true);

        var dto = await CreateHandler().Handle(new CloseFiscalYearCommand(year.Id), CancellationToken.None);

        Assert.True(year.IsClosed);
        Assert.Equal(("year_end", "completed", "0.0000"), (dto.ClosingType, dto.Status, dto.NetIncomeAmount));
        Assert.Equal(_harness.FiscalPeriods.Items.Single(p => p.FiscalYearId == year.Id && p.PeriodNumber == 12).Id, dto.FiscalPeriodId);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new CloseFiscalYearCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    private CloseFiscalYearCommandHandler CreateHandler() => new(_harness.Closing);
}
