// <copyright file="ApproveFiscalYearAgmCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ApproveFiscalYearAgmCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_RecordsTheApprovalAndShowsTheYearWithItsPeriods()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);

        var dto = await CreateHandler().Handle(new ApproveFiscalYearAgmCommand(year.Id) { ResolutionReference = new Optional<string?>("AGM-2027") }, CancellationToken.None);

        Assert.Equal((true, _harness.UserId, "AGM-2027", "2027-01-15T10:00:00+00:00"), (dto.IsLocked, dto.AgmApprovedBy, dto.AgmResolutionReference, dto.AgmApprovedAt));
        Assert.Equal(12, dto.Periods!.Count);
    }

    [Fact]
    public async Task Handle_AcceptsNoReference()
    {
        var year = _harness.AddCalendarYear(closed: true);
        year.Close(_harness.Now.AddDays(-1), _harness.UserId);

        var dto = await CreateHandler().Handle(new ApproveFiscalYearAgmCommand(year.Id), CancellationToken.None);

        Assert.Null(dto.AgmResolutionReference);
        Assert.NotNull(dto.AgmApprovedAt);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new ApproveFiscalYearAgmCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    private ApproveFiscalYearAgmCommandHandler CreateHandler() => new(_harness.Closing, _harness.FiscalPeriods);
}
