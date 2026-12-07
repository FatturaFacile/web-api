// <copyright file="GenerateAccrualReversalsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateAccrualReversalsCommandHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Handle_ReversesThePostedClosingEntries()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28));
        _ = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);

        var result = await new GenerateAccrualReversalsCommandHandler(_harness.Closing).Handle(new GenerateAccrualReversalsCommand(), CancellationToken.None);

        Assert.Single(result.Reversed);
        Assert.Empty(result.Failed);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GenerateAccrualReversalsCommandHandler(_harness.Closing).Handle(null!, CancellationToken.None));
}
