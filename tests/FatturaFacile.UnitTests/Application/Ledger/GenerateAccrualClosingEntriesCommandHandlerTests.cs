// <copyright file="GenerateAccrualClosingEntriesCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateAccrualClosingEntriesCommandHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_PostsTheClosingEntriesOfTheYear()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28));

        var result = await new GenerateAccrualClosingEntriesCommandHandler(_harness.Closing).Handle(new GenerateAccrualClosingEntriesCommand { AutoGenerateReversals = true }, CancellationToken.None);

        Assert.Equal("2026-12-31", result.CutoffDate);
        Assert.Single(result.Posted);
        Assert.Single(result.Reversals.Reversed);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GenerateAccrualClosingEntriesCommandHandler(_harness.Closing).Handle(null!, CancellationToken.None));
}
