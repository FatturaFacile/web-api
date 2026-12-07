// <copyright file="RunFxRevaluationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RunFxRevaluationCommandHandlerTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task Handle_RevaluesTheOpenItemsAndReturnsTheRows()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var rows = await new RunFxRevaluationCommandHandler(_harness.Service).Handle(new RunFxRevaluationCommand { RevaluationDate = YearEnd, Currency = "usd" }, CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal(("2026-12-31", FxRevaluationSides.Receivable, "USD", "1.25000000"), (row.RevaluationDate, row.Side, row.Currency, row.ClosingRate));
        Assert.Equal(("1000.0000", "900.0000", "800.0000", "-100.0000"), (row.OpenAmount, row.BookValue, row.RevaluedValue, row.Difference));
        Assert.NotNull(row.JournalEntryId);
    }

    [Fact]
    public async Task Handle_WithNothingToRevalueIsRefused() =>
        await Assert.ThrowsAsync<RequestValidationException>(() => new RunFxRevaluationCommandHandler(_harness.Service).Handle(new RunFxRevaluationCommand { RevaluationDate = YearEnd }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new RunFxRevaluationCommandHandler(_harness.Service).Handle(null!, CancellationToken.None));
}
