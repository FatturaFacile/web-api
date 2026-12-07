// <copyright file="LetterJournalLinesCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LetterJournalLinesCommandHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<JournalLineLettering> _letterings = new();
    private readonly Mock<ITenantCalendar> _calendar = new();

    public LetterJournalLinesCommandHandlerTests()
    {
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2026, 4, 15));
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
    }

    [Fact]
    public async Task Handle_LettersTheLinesOnTheDateOfToday()
    {
        var lines = await _harness.PostCancellingLinesAsync(March);

        var result = await Handler().Handle(new LetterJournalLinesCommand { JournalLineIds = [.. lines.Select(id => id.ToString("D"))] }, CancellationToken.None);

        Assert.Equal(("AA", "2026-04-15", 2), (result.LetteringCode, result.LetteredOn, result.Lines));
        Assert.Equal(2, _letterings.Items.Count);
    }

    [Fact]
    public async Task Handle_LettersTheLinesOnTheGivenDate()
    {
        var lines = await _harness.PostCancellingLinesAsync(March);

        var result = await Handler().Handle(new LetterJournalLinesCommand { JournalLineIds = [.. lines.Select(id => id.ToString("D"))], LetteredOn = March }, CancellationToken.None);

        Assert.Equal("2026-03-31", result.LetteredOn);
    }

    [Fact]
    public async Task Handle_RefusesACallerWithoutAnAccountingRole()
    {
        var handler = new LetterJournalLinesCommandHandler(new LedgerHarness().Access, new JournalLetteringService(_letterings, _harness.Lines, _harness.Entries), _calendar.Object);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new LetterJournalLinesCommand { JournalLineIds = [] }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private LetterJournalLinesCommandHandler Handler() =>
        new(_harness.Ledger.Access, new JournalLetteringService(_letterings, _harness.Lines, _harness.Entries), _calendar.Object);
}
