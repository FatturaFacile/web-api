// <copyright file="GetConsolidatedTrialBalanceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidatedTrialBalanceQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheTrialBalanceOfTheRun()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 10m);
        _ = _harness.AddRunBalance(run, _harness.Parent, "3000", "equity", -10m);

        var report = await Handler().Handle(new GetConsolidatedTrialBalanceQuery(run.Id), CancellationToken.None);

        Assert.Equal(["1000", "3000"], report.Rows.Select(r => r.AccountCode));
        Assert.True(report.IsBalanced);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidatedTrialBalanceQueryHandler Handler() => new(new ConsolidatedStatementService(_harness.RunStore, new InMemoryRepository<StatementScheme>(), new InMemoryRepository<StatementSchemeRow>()));
}
