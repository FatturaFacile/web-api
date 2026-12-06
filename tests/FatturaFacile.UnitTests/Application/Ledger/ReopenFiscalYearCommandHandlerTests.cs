// <copyright file="ReopenFiscalYearCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ReopenFiscalYearCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReopensTheYearAndShowsItWithItsPeriods()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);

        var dto = await CreateHandler().Handle(new ReopenFiscalYearCommand(year.Id) { Reason = new Optional<string?>("Audit adjustments") }, CancellationToken.None);

        Assert.Equal(("open", false, "Audit adjustments", _harness.UserId), (dto.Status, dto.IsLocked, dto.ReopenReason, dto.ReopenedBy));
        Assert.Equal(12, dto.Periods!.Count);
        Assert.Equal("open", dto.Periods.Single(p => p.PeriodNumber == 12).Status);
        Assert.Equal("closed", dto.Periods.Single(p => p.PeriodNumber == 11).Status);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new ReopenFiscalYearCommand(Guid.NewGuid()) { Reason = new Optional<string?>("Audit") }, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    private ReopenFiscalYearCommandHandler CreateHandler() => new(_harness.Closing, _harness.FiscalPeriods);
}
