// <copyright file="IntragroupTransactionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class IntragroupTransactionTests
{
    [Fact]
    public void New_KeepsTheRequiredValuesAndTheDefaults()
    {
        var group = Guid.NewGuid();
        var seller = Guid.NewGuid();
        var buyer = Guid.NewGuid();
        var asset = Guid.NewGuid();
        var profit = Guid.NewGuid();

        var transaction = new IntragroupTransaction(group, seller, buyer, ConsolidationVocabulary.AssetFixed, new DateOnly(2026, 5, 1), asset, profit);

        Assert.Equal((group, seller, buyer, ConsolidationVocabulary.AssetFixed, new DateOnly(2026, 5, 1), asset, profit), (transaction.GroupId, transaction.SellerTenantId, transaction.BuyerTenantId, transaction.AssetType, transaction.TransactionDate, transaction.AssetAccountId, transaction.ProfitAccountId));
        Assert.Equal(100m, transaction.RemainingPercentage);
        Assert.Equal("EUR", transaction.Currency);
        Assert.Null(transaction.RelationId);
        Assert.Null(transaction.Description);
        Assert.Null(transaction.SalePrice);
        Assert.Null(transaction.MarginAmount);
        Assert.Null(transaction.OpeningRemainingPercentage);
        Assert.Null(transaction.UsefulLifeYears);
        Assert.Null(transaction.DepreciationAccountId);
        Assert.Null(transaction.TenantId);
    }

    [Fact]
    public void New_RejectsTheSameCompanyOnBothSides()
    {
        var tenant = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new IntragroupTransaction(Guid.NewGuid(), tenant, tenant, ConsolidationVocabulary.AssetInventory, new DateOnly(2026, 5, 1), Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public void New_RejectsAnUnknownAssetType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new IntragroupTransaction(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "other", new DateOnly(2026, 5, 1), Guid.NewGuid(), Guid.NewGuid()));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var transaction = New();
        var tenant = Guid.NewGuid();

        transaction.AssignTenant(tenant);

        Assert.Equal(tenant, transaction.TenantId);
    }

    [Fact]
    public void Describe_SetsTheTermsAndComputesTheMarginFromPriceAndCost()
    {
        var transaction = New();
        var relation = Guid.NewGuid();

        transaction.Describe(relation, "  Stock  ", "usd", 150m, 100m, marginAmount: null);

        Assert.Equal((relation, "Stock", "USD", 150m, 100m, 50m), (transaction.RelationId, transaction.Description, transaction.Currency, transaction.SalePrice, transaction.SellerCost, transaction.MarginAmount));
    }

    [Fact]
    public void Describe_KeepsAStatedMarginAndTheDefaultCurrency()
    {
        var transaction = New();

        transaction.Describe(null, null, null, 150m, 100m, 30m);

        Assert.Equal((30m, "EUR", null), (transaction.MarginAmount, transaction.Currency, transaction.Description));
    }

    [Theory]
    [InlineData(150, null)]
    [InlineData(null, 100)]
    [InlineData(null, null)]
    public void Describe_LeavesTheMarginOpenWithoutBothPriceAndCost(int? price, int? cost)
    {
        var transaction = New();

        transaction.Describe(null, null, null, price, cost, null);

        Assert.Null(transaction.MarginAmount);
    }

    [Theory]
    [InlineData("US")]
    [InlineData("12A")]
    public void Describe_RejectsAnInvalidCurrency(string currency) =>
        Assert.Throws<ArgumentException>(() => New().Describe(null, null, currency, null, null, null));

    [Fact]
    public void Track_SetsThePercentagesAndTheFixedAssetTerms()
    {
        var transaction = New();
        var depreciation = Guid.NewGuid();

        transaction.Track(40m, 60m, 5, depreciation);

        Assert.Equal((40m, 60m, 5, depreciation), (transaction.RemainingPercentage, transaction.OpeningRemainingPercentage, transaction.UsefulLifeYears, transaction.DepreciationAccountId));
    }

    [Fact]
    public void Track_FallsBackToHundredPercentAndAcceptsTheLimits()
    {
        var transaction = New();

        transaction.Track(null, 0m, 1, null);
        Assert.Equal((100m, 0m, 1), (transaction.RemainingPercentage, transaction.OpeningRemainingPercentage, transaction.UsefulLifeYears));
        transaction.Track(0m, 100m, 100, null);
        Assert.Equal((0m, 100m, 100), (transaction.RemainingPercentage, transaction.OpeningRemainingPercentage, transaction.UsefulLifeYears));
        transaction.Track(100m, null, null, null);
        Assert.Equal((100m, null, null), (transaction.RemainingPercentage, transaction.OpeningRemainingPercentage, transaction.UsefulLifeYears));
    }

    [Theory]
    [InlineData(-1, 0, 1)]
    [InlineData(101, 0, 1)]
    [InlineData(50, -1, 1)]
    [InlineData(50, 101, 1)]
    [InlineData(50, 50, 0)]
    [InlineData(50, 50, 101)]
    public void Track_RejectsValuesOutOfRange(int remaining, int opening, int life) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => New().Track(remaining, opening, life, null));

    private static IntragroupTransaction New() =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), ConsolidationVocabulary.AssetInventory, new DateOnly(2026, 5, 1), Guid.NewGuid(), Guid.NewGuid());
}
