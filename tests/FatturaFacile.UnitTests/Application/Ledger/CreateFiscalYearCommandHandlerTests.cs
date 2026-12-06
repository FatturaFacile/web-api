// <copyright file="CreateFiscalYearCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateFiscalYearCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesAnOpenYearWithoutPeriodsAndLeavesThePeriodsOutOfTheAnswer()
    {
        var command = new CreateFiscalYearCommand
        {
            YearCode = new Optional<string?>("FY2026"),
            StartDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            EndDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.FiscalYears.Added);
        Assert.Equal((stored.Id, "FY2026", "2026-01-01", "2026-12-31", "open", false), (dto.Id, dto.YearCode, dto.StartDate, dto.EndDate, dto.Status, dto.IsLocked));
        Assert.Null(dto.Periods);
        Assert.Empty(_harness.FiscalPeriods.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private CreateFiscalYearCommandHandler CreateHandler() => new(_harness.FiscalYears, _harness.UnitOfWork.Object);
}
