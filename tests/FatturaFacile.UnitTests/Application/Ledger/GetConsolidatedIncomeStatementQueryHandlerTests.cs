// <copyright file="GetConsolidatedIncomeStatementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidatedIncomeStatementQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheIncomeStatementOfTheRun()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunBalance(run, _harness.Parent, "4000", "revenue", -50m);
        _ = _harness.AddRunBalance(run, _harness.Parent, "6000", "expense", 10m);

        var report = await Handler().Handle(new GetConsolidatedIncomeStatementQuery(run.Id), CancellationToken.None);

        Assert.Equal("40.0000", report.NetIncome);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidatedIncomeStatementQueryHandler Handler() => new(new ConsolidatedStatementService(_harness.RunStore, new InMemoryRepository<StatementScheme>(), new InMemoryRepository<StatementSchemeRow>()));
}
