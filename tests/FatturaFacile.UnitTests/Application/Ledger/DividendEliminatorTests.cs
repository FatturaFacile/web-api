// <copyright file="DividendEliminatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DividendEliminatorTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _payer = Guid.NewGuid();
    private readonly Guid _receiver = Guid.NewGuid();
    private readonly Guid _income = Guid.NewGuid();
    private readonly Guid _equity = Guid.NewGuid();

    [Fact]
    public void Apply_EliminatesTheDividendIncomeAgainstTheEquityOfThePayer()
    {
        var workspace = Run(ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 50m, _income, _equity));

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentDividend, posted.Adjustment.AdjustmentType);
        Assert.Equal("Elimination of the dividend of Payer to Receiver", posted.Adjustment.Description);
        Assert.Equal(_receiver, posted.Adjustment.MemberTenantId);
        Assert.Null(posted.Adjustment.RelationId);
        Assert.Equal([_receiver, _payer], posted.Lines.Select(l => l.EntityTenantId));
        Assert.Equal(["7000", "3400"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([50m, -50m], posted.Lines.Select(l => l.Net));
        Assert.Equal(50m, posted.Adjustment.Amount);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_EliminatesEveryDividend()
    {
        var workspace = Run(
            ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 30m, _income, _equity),
            ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 20m, _income, _equity));

        Assert.Equal([30m, 20m], workspace.Adjustments.Select(a => a.Adjustment.Amount));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Apply_WarnsWhenTheIncomeOrTheEquityHasNoBalance(bool missingIncome)
    {
        var dividend = ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 50m, missingIncome ? Guid.NewGuid() : _income, missingIncome ? _equity : Guid.NewGuid());

        var workspace = Run(dividend);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The dividend of Payer to Receiver has no balance on its accounts: it is not eliminated."], workspace.Warnings);
    }

    [Fact]
    public void Apply_ContinuesWithTheNextDividendAfterAMissingBalance()
    {
        var workspace = Run(
            ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 30m, Guid.NewGuid(), _equity),
            ConsolidationEngineFixtures.Dividend(_group, _payer, _receiver, 20m, _income, _equity));

        Assert.Equal([20m], workspace.Adjustments.Select(a => a.Adjustment.Amount));
        Assert.Single(workspace.Warnings);
    }

    [Fact]
    public void Apply_RejectsANullWorkspace() =>
        Assert.Throws<ArgumentNullException>(() => DividendEliminator.Apply(null!));

    private ConsolidationWorkspace Run(params IntragroupDividend[] dividends)
    {
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _payer), "Payer", "EUR", [ConsolidationEngineFixtures.Account(_equity, "3400", "equity", 50m)]),
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _receiver), "Receiver", "EUR", [ConsolidationEngineFixtures.Account(_income, "7000", "revenue", -50m)]),
        };
        var workspace = ConsolidationEngineFixtures.Built(ConsolidationEngineFixtures.Inputs(_group, members, dividends: dividends));
        DividendEliminator.Apply(workspace);
        return workspace;
    }
}
