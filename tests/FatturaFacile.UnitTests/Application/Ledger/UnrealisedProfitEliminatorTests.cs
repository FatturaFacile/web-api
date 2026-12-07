// <copyright file="UnrealisedProfitEliminatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UnrealisedProfitEliminatorTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _seller = Guid.NewGuid();
    private readonly Guid _buyer = Guid.NewGuid();
    private readonly Guid _profit = Guid.NewGuid();
    private readonly Guid _asset = Guid.NewGuid();
    private readonly Guid _depreciation = Guid.NewGuid();

    [Fact]
    public void Apply_EliminatesTheMarginFromTheProfitOfTheSellerAndTheAssetOfTheBuyer()
    {
        var workspace = Run(Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m));

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentUnrealisedProfit, posted.Adjustment.AdjustmentType);
        Assert.Equal("Elimination of the unrealised profit of Seller on inventory sold to Buyer", posted.Adjustment.Description);
        Assert.Equal(_seller, posted.Adjustment.MemberTenantId);
        Assert.Null(posted.Adjustment.RelationId);
        Assert.Equal(["4000", "1400"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([200m, -200m], posted.Lines.Select(l => l.Net));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_EliminatesOnlyTheShareThatIsStillInTheGroup()
    {
        var transaction = Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m);
        transaction.Track(remainingPercentage: 25m, openingRemainingPercentage: null, usefulLifeYears: null, depreciationAccountId: null);

        var workspace = Run(transaction);

        Assert.Equal([50m, -50m], Assert.Single(workspace.Adjustments).Lines.Select(l => l.Net));
    }

    [Fact]
    public void Apply_TranslatesTheMarginWithTheRate()
    {
        var workspace = RunAt(2m, Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m));

        Assert.Equal([400m, -400m], Assert.Single(workspace.Adjustments).Lines.Select(l => l.Net));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-5)]
    public void Apply_SkipsATransactionWithoutPositiveMargin(int? margin)
    {
        var workspace = Run(Transaction(ConsolidationVocabulary.AssetInventory, margin));

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Apply_WarnsWhenTheProfitOrTheAssetHasNoBalance(bool missingProfit)
    {
        var transaction = ConsolidationEngineFixtures.Transaction(_group, _seller, _buyer, ConsolidationVocabulary.AssetInventory, missingProfit ? _asset : Guid.NewGuid(), missingProfit ? Guid.NewGuid() : _profit, 200m);

        var workspace = Run(transaction);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The transaction of Seller to Buyer has no balance on its accounts: its profit is not eliminated."], workspace.Warnings);
    }

    [Fact]
    public void Apply_ReleasesTheProfitOfAFixedAssetWithTheDepreciationOfTheBuyer()
    {
        var transaction = Transaction(ConsolidationVocabulary.AssetFixed, margin: 200m);
        transaction.Track(remainingPercentage: null, openingRemainingPercentage: null, usefulLifeYears: 5, depreciationAccountId: _depreciation);

        var workspace = Run(transaction);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(["4000", "1400", "6100"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([200m, -160.0274m, -39.9726m], posted.Lines.Select(l => l.Net));
        Assert.Equal(0m, ConsolidationEngineFixtures.NetOfAdjustments(workspace));
    }

    [Fact]
    public void Apply_ReleasesTheWholeProfitOnceTheUsefulLifeIsOver()
    {
        var transaction = new IntragroupTransaction(_group.Id, _seller, _buyer, ConsolidationVocabulary.AssetFixed, new DateOnly(2025, 1, 1), _asset, _profit);
        transaction.Describe(relationId: null, description: null, currency: null, salePrice: null, sellerCost: null, marginAmount: 200m);
        transaction.Track(remainingPercentage: null, openingRemainingPercentage: null, usefulLifeYears: 1, depreciationAccountId: _depreciation);

        var posted = Assert.Single(Run(transaction).Adjustments);

        Assert.Equal(["4000", "6100"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([200m, -200m], posted.Lines.Select(l => l.Net));
    }

    [Theory]
    [InlineData(ConsolidationVocabulary.AssetInventory, 5, true)]
    [InlineData(ConsolidationVocabulary.AssetFixed, null, true)]
    [InlineData(ConsolidationVocabulary.AssetFixed, 5, false)]
    public void Apply_DoesNotReleaseTheProfitWithoutFixedAssetLifeAndDepreciationBalance(string assetType, int? life, bool withDepreciationAccount)
    {
        var depreciationAccount = withDepreciationAccount ? _depreciation : Guid.NewGuid();
        var transaction = Transaction(assetType, margin: 200m);
        transaction.Track(remainingPercentage: null, openingRemainingPercentage: null, usefulLifeYears: life, depreciationAccountId: depreciationAccount);

        var posted = Assert.Single(Run(transaction).Adjustments);

        Assert.Equal([200m, -200m], posted.Lines.Select(l => l.Net));
    }

    [Fact]
    public void Apply_PostsTheDeferredTaxOnTheUnrealisedProfit()
    {
        _group.SetUnrealisedProfitTax(deferredTax: true, taxRate: 24m);

        var workspace = Run(Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m));

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(["4000", "1400", "CONS-DTA", "CONS-UPR"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([200m, -200m, 48m, -48m], posted.Lines.Select(l => l.Net));
        Assert.Equal(["revenue", "asset", "asset", "expense"], posted.Lines.Select(l => l.AccountType));
        Assert.Null(posted.Lines[2].EntityTenantId);
    }

    [Theory]
    [InlineData(false, 24)]
    [InlineData(true, 0)]
    [InlineData(true, null)]
    public void Apply_PostsNoDeferredTaxWithoutPolicyOrPositiveRate(bool deferredTax, int? rate)
    {
        _group.SetUnrealisedProfitTax(deferredTax, rate);

        var posted = Assert.Single(Run(Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m)).Adjustments);

        Assert.Equal(2, posted.Lines.Count);
    }

    [Fact]
    public void Apply_EliminatesEveryTransaction()
    {
        var workspace = Run(Transaction(ConsolidationVocabulary.AssetInventory, margin: 200m), Transaction(ConsolidationVocabulary.AssetInventory, margin: 100m));

        Assert.Equal([200m, 100m], workspace.Adjustments.Select(a => a.Adjustment.Amount));
    }

    [Fact]
    public void Apply_RejectsANullWorkspace() =>
        Assert.Throws<ArgumentNullException>(() => UnrealisedProfitEliminator.Apply(null!));

    private IntragroupTransaction Transaction(string assetType, decimal? margin) =>
        ConsolidationEngineFixtures.Transaction(_group, _seller, _buyer, assetType, _asset, _profit, margin);

    private ConsolidationWorkspace Run(params IntragroupTransaction[] transactions) =>
        RunAt(1m, transactions);

    private ConsolidationWorkspace RunAt(decimal rate, params IntragroupTransaction[] transactions)
    {
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _seller), "Seller", "EUR", [ConsolidationEngineFixtures.Account(_profit, "4000", "revenue", -1000m)]),
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _buyer),
                "Buyer",
                "EUR",
                [ConsolidationEngineFixtures.Account(_asset, "1400", "asset", 1000m), ConsolidationEngineFixtures.Account(_depreciation, "6100", "expense", 50m)]),
        };
        var inputs = ConsolidationEngineFixtures.Inputs(_group, members, transactions: [.. transactions.Select(t => new TransactionInput(t, rate))]);
        var workspace = ConsolidationEngineFixtures.Built(inputs);
        UnrealisedProfitEliminator.Apply(workspace);
        return workspace;
    }
}
