// <copyright file="CarryForwardFiscalYearCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CarryForwardFiscalYearCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ShowsTheOpeningEntryThatWasPosted()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now, _harness.UserId);
        var entry = new YearEndJournal(Guid.NewGuid(), "OPEN-FY2027", 3, new DateOnly(2027, 1, 1));
        _harness.YearEnd.Setup(g => g.OpenAsync(It.IsAny<YearEndOpeningRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        var dto = await CreateHandler().Handle(new CarryForwardFiscalYearCommand(year.Id), CancellationToken.None);

        Assert.Equal((entry.Id, "OPEN-FY2027"), (dto.JournalEntryId, dto.EntryNumber));
    }

    [Fact]
    public async Task Handle_ShowsNullsWhenNothingWasCarriedForward()
    {
        var year = _harness.AddCalendarYear();
        year.Close(_harness.Now, _harness.UserId);

        var dto = await CreateHandler().Handle(new CarryForwardFiscalYearCommand(year.Id), CancellationToken.None);

        Assert.Null(dto.JournalEntryId);
        Assert.Null(dto.EntryNumber);
    }

    [Fact]
    public async Task Handle_IsRefusedForAYearThatIsNotClosedAndForAnUnknownOne()
    {
        var year = _harness.AddCalendarYear();

        var open = await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(new CarryForwardFiscalYearCommand(year.Id), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new CarryForwardFiscalYearCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotClosedForCarryForward, open.Code);
        Assert.Equal(FiscalCalendarErrors.YearNotFound, unknown.Code);
    }

    private CarryForwardFiscalYearCommandHandler CreateHandler() => new(_harness.Closing);
}
