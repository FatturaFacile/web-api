// <copyright file="ConsolidatedMovementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidatedMovementsTests
{
    private readonly Guid _run = Guid.NewGuid();

    [Fact]
    public void Build_SumsTheBalancesAndTheAdjustmentLinesByAccountCode()
    {
        var movements = ConsolidatedMovements.Build(
            [Balance("1000", "Cash", "asset", 100m), Balance("2000", "Payable", "liability", -50m), Balance("3000", "Capital", "equity", -20m), Balance("1000", "Other cash", "asset", 40m)],
            [Line("1000", "Cash", "asset", debit: 0m, credit: 30m), Line("2000", "Payable", "liability", debit: 50m, credit: 0m), Line("3000", "Capital", "equity", debit: 0m, credit: 5m)]);

        Assert.Equal(["1000", "3000"], movements.Select(m => m.AccountCode));
        Assert.Equal([110m, 0m], movements.Select(m => m.Debit));
        Assert.Equal([0m, 25m], movements.Select(m => m.Credit));
        Assert.Equal("Cash", movements[0].AccountName);
        Assert.Equal("asset", movements[0].AccountType);
        Assert.Equal("equity", movements[1].AccountType);
    }

    [Fact]
    public void Build_OrdersTheAccountsByCode()
    {
        var movements = ConsolidatedMovements.Build([Balance("B", "B", "asset", 1m), Balance("A", "A", "asset", 2m), Balance("C", "C", "asset", 3m)], []);

        Assert.Equal(["A", "B", "C"], movements.Select(m => m.AccountCode));
    }

    [Fact]
    public void Build_GivesEveryAccountAStableIdentifier()
    {
        var first = ConsolidatedMovements.Build([Balance("1000", "Cash", "asset", 1m)], []);
        var second = ConsolidatedMovements.Build([Balance("1000", "Cash", "asset", 9m)], []);

        Assert.Equal(first[0].AccountId, second[0].AccountId);
        Assert.Equal(ConsolidatedMovements.IdOf("1000"), first[0].AccountId);
    }

    [Fact]
    public void Build_ReturnsNothingForNoRows() =>
        Assert.Empty(ConsolidatedMovements.Build([], []));

    [Fact]
    public void Build_RejectsNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidatedMovements.Build(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidatedMovements.Build([], null!));
    }

    [Fact]
    public void IdOf_IsDeterministicAndDistinctPerCode()
    {
        Assert.Equal(ConsolidatedMovements.IdOf("CONS-GW"), ConsolidatedMovements.IdOf("CONS-GW"));
        Assert.NotEqual(ConsolidatedMovements.IdOf("CONS-GW"), ConsolidatedMovements.IdOf("CONS-DIFF"));
        Assert.NotEqual(Guid.Empty, ConsolidatedMovements.IdOf("CONS-GW"));
    }

    [Fact]
    public void IdOf_RejectsANullCode() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidatedMovements.IdOf(null!));

    private ConsolidationRunBalance Balance(string code, string name, string type, decimal net) =>
        new(_run, Guid.NewGuid(), Guid.NewGuid(), code, name, type, ConsolidationVocabulary.MethodFull, 100m, "EUR", net, ConsolidationVocabulary.RateNone, 1m, net, 100m);

    private ConsolidationAdjustmentLine Line(string code, string name, string type, decimal debit, decimal credit) =>
        new(_run, Guid.NewGuid(), 1, entityTenantId: null, code, name, type, debit, credit);
}
