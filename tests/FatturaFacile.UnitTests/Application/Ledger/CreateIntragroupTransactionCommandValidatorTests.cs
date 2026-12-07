// <copyright file="CreateIntragroupTransactionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntragroupTransactionCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly ConsolidationGroup _group;

    public CreateIntragroupTransactionCommandValidatorTests()
    {
        _group = _harness.AddGroup();
        _ = _harness.AddMember(_group, _harness.Parent);
        _ = _harness.AddMember(_group, _harness.Subsidiary);
    }

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_AcceptsTheLimitsAndTheRelationOfTheGroup()
    {
        var relation = _harness.AddRelation(_group, _harness.Parent, _harness.Subsidiary);

        var result = await Validator().ValidateAsync(Valid() with
        {
            RelationId = relation.Id,
            Currency = "CHF",
            Description = new string('d', IntragroupTransaction.DescriptionMaxLength),
            AssetType = "fixed_asset",
            SalePrice = -1.2345m,
            SellerCost = 0m,
            MarginAmount = 1.2345m,
            RemainingPercentage = 0m,
            OpeningRemainingPercentage = 100m,
            UsefulLifeYears = 100,
        });

        Assert.Empty(Properties(result));
    }

    [Fact]
    public async Task Validate_LeavesAnUnknownGroupToTheHandler() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { GroupId = Guid.NewGuid(), RelationId = Guid.NewGuid(), SellerTenantId = _harness.Outsider.Id })));

    [Fact]
    public async Task Validate_RequiresTheMandatoryFields()
    {
        var result = await Validator().ValidateAsync(new CreateIntragroupTransactionCommand(_group.Id));

        Assert.Equal(["asset_account_id", "asset_type", "buyer_tenant_id", "profit_account_id", "seller_tenant_id", "transaction_date"], Properties(result));
    }

    [Fact]
    public async Task Validate_SellerAndBuyerMustDifferAndBeMembers()
    {
        var same = await Validator().ValidateAsync(Valid() with { BuyerTenantId = _harness.Parent.Id });
        var outsiders = await Validator().ValidateAsync(Valid() with { SellerTenantId = _harness.Outsider.Id, BuyerTenantId = Guid.NewGuid() });

        Assert.Equal(["buyer_tenant_id"], Properties(same));
        Assert.Equal(["buyer_tenant_id", "seller_tenant_id"], Properties(outsiders));
    }

    [Fact]
    public async Task Validate_TheRelationMustBelongToTheGroup()
    {
        var other = _harness.AddGroup("Other");
        var foreign = _harness.AddRelation(other, _harness.Parent, _harness.Subsidiary);

        Assert.Equal(["relation_id"], Properties(await Validator().ValidateAsync(Valid() with { RelationId = foreign.Id })));
        Assert.Equal(["relation_id"], Properties(await Validator().ValidateAsync(Valid() with { RelationId = Guid.NewGuid() })));
    }

    [Fact]
    public async Task Validate_TheAssetTypeCurrencyAndDescriptionAreChecked()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            AssetType = "land",
            Currency = "eur",
            Description = new string('d', IntragroupTransaction.DescriptionMaxLength + 1),
        });

        Assert.Equal(["asset_type", "currency", "description"], Properties(result));
        Assert.Equal(["currency"], Properties(await Validator().ValidateAsync(Valid() with { Currency = "EU" })));
    }

    [Fact]
    public async Task Validate_AmountsHaveAtMostFourDecimals()
    {
        var result = await Validator().ValidateAsync(Valid() with { SalePrice = 1.00001m, SellerCost = 1.00001m, MarginAmount = 1.00001m });

        Assert.Equal(["margin_amount", "sale_price", "seller_cost"], Properties(result));
    }

    [Fact]
    public async Task Validate_PercentagesAreFromZeroToHundredWithFourDecimals()
    {
        var range = await Validator().ValidateAsync(Valid() with { RemainingPercentage = 100.5m, OpeningRemainingPercentage = -1m });
        var decimals = await Validator().ValidateAsync(Valid() with { RemainingPercentage = 50.12345m, OpeningRemainingPercentage = 50.12345m });

        Assert.Equal(["opening_remaining_percentage", "remaining_percentage"], Properties(range));
        Assert.Equal(["opening_remaining_percentage", "remaining_percentage"], Properties(decimals));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Validate_TheUsefulLifeIsFromOneToHundredYears(int years)
    {
        var result = await Validator().ValidateAsync(Valid() with { UsefulLifeYears = years });

        Assert.Equal(["useful_life_years"], Properties(result));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateIntragroupTransactionCommandValidator Validator() => new(_harness.MemberCheck, _harness.Groups, _harness.Relations);

    private CreateIntragroupTransactionCommand Valid() => new(_group.Id)
    {
        SellerTenantId = _harness.Parent.Id,
        BuyerTenantId = _harness.Subsidiary.Id,
        AssetType = "inventory",
        TransactionDate = new DateOnly(2026, 1, 20),
        AssetAccountId = Guid.NewGuid(),
        ProfitAccountId = Guid.NewGuid(),
    };
}
