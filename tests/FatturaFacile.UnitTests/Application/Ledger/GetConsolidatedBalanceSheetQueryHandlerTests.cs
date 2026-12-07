// <copyright file="GetConsolidatedBalanceSheetQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidatedBalanceSheetQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheBalanceSheetOfTheRun()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 100m);
        _ = _harness.AddRunBalance(run, _harness.Parent, "3000", "equity", -100m);

        var report = await Handler().Handle(new GetConsolidatedBalanceSheetQuery(run.Id), CancellationToken.None);

        Assert.Equal("100.0000", report.TotalAssets);
        Assert.True(report.IsBalanced);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidatedBalanceSheetQueryHandler Handler() => new(new ConsolidatedStatementService(_harness.RunStore, new InMemoryRepository<StatementScheme>(), new InMemoryRepository<StatementSchemeRow>()));
}
