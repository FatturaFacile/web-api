// <copyright file="ListStatementSchemesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListStatementSchemesQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutSchemes_ReturnsAnEmptyList()
    {
        var result = await CreateHandler().Handle(new ListStatementSchemesQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ListsTheSchemesByNameWithTheirRowsInOrder()
    {
        var income = new StatementScheme("Income", StatementSchemeRules.IncomeStatement, null);
        var balance = new StatementScheme("Balance", StatementSchemeRules.BalanceSheet, null);
        _harness.StatementSchemes.Items.Add(income);
        _harness.StatementSchemes.Items.Add(balance);
        _harness.StatementRows.Items.Add(Row(income, 1, "I2"));
        _harness.StatementRows.Items.Add(Row(income, 0, "I1"));
        _harness.StatementRows.Items.Add(Row(balance, 0, "B1"));

        var result = await CreateHandler().Handle(new ListStatementSchemesQuery(), CancellationToken.None);

        Assert.Equal(["Balance", "Income"], result.Select(s => s.Name));
        Assert.Equal(["B1"], result[0].Rows.Select(r => r.Code));
        Assert.Equal(["I1", "I2"], result[1].Rows.Select(r => r.Code));
    }

    [Fact]
    public async Task Handle_ASchemeWithoutRows_HasAnEmptyRowList()
    {
        _harness.StatementSchemes.Items.Add(new StatementScheme("Lonely", StatementSchemeRules.BalanceSheet, null));

        var result = await CreateHandler().Handle(new ListStatementSchemesQuery(), CancellationToken.None);

        Assert.Empty(Assert.Single(result).Rows);
    }

    private static StatementSchemeRow Row(StatementScheme scheme, int order, string code) =>
        new(scheme.Id, order, new StatementRowDefinition(code, "Label " + code, StatementSchemeRules.Heading, null, [], []));

    private ListStatementSchemesQueryHandler CreateHandler() => new(_harness.StatementSchemes, _harness.StatementRows, _harness.Executor);
}
