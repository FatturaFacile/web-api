// <copyright file="GetConsolidatedReclassifiedQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidatedReclassifiedQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly InMemoryRepository<StatementScheme> _schemes = new();
    private readonly InMemoryRepository<StatementSchemeRow> _rows = new();

    [Fact]
    public async Task Handle_LaysTheSchemeOutOverTheRun()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 100m);
        var scheme = new StatementScheme("Scheme", StatementSchemeRules.BalanceSheet, description: null);
        _schemes.Items.Add(scheme);
        _rows.Items.Add(new StatementSchemeRow(scheme.Id, 0, new StatementRowDefinition("AST", "Assets", StatementSchemeRules.Accounts, null, ["1"], [])));

        var report = await Handler().Handle(new GetConsolidatedReclassifiedQuery(run.Id) { SchemeId = scheme.Id }, CancellationToken.None);

        Assert.Equal((run.Id, scheme.Id), (report.RunId, report.SchemeId));
        Assert.Equal("100.0000", Assert.Single(report.Rows).Amount);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownScheme()
    {
        var run = _harness.AddRun(_harness.AddGroup());

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetConsolidatedReclassifiedQuery(run.Id) { SchemeId = Guid.NewGuid() }, CancellationToken.None));

        Assert.Equal(LedgerErrors.StatementSchemeNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidatedReclassifiedQueryHandler Handler() => new(new ConsolidatedStatementService(_harness.RunStore, _schemes, _rows));
}
