// <copyright file="PricingEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.UnitTests.Domain.Pricing;

public sealed class PricingEntitiesTests
{
    private static readonly Guid Customer = Guid.NewGuid();
    private static readonly Guid Product = Guid.NewGuid();

    [Fact]
    public void SpecialPrice_StartsWithMultiplicativeDiscountAndAnUpperCaseCurrency()
    {
        var price = new CustomerSpecialPrice(Customer, Product, " chf ");

        Assert.Equal("CHF", price.Currency);
        Assert.Equal(DiscountModes.Multiplicative, price.DiscountMode);
        Assert.Null(price.FixedPrice);
        Assert.Null(price.TenantId);
        price.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, price.TenantId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("CHFF")]
    [InlineData("CH")]
    public void SpecialPrice_RefusesAMalformedCurrency(string currency)
    {
        Assert.ThrowsAny<ArgumentException>(() => new CustomerSpecialPrice(Customer, Product, currency));
        Assert.ThrowsAny<ArgumentException>(() => new CustomerSpecialPrice(Customer, Product, "CHF").ChangeCurrency(currency));
    }

    [Fact]
    public void SpecialPrice_Setters_ChangeTheAgreement()
    {
        var price = new CustomerSpecialPrice(Customer, Product, "CHF");
        var customer = Guid.NewGuid();
        var product = Guid.NewGuid();

        price.Target(customer, product);
        price.ChangeCurrency("eur");
        price.SetFixedPrice(7.5m);
        price.SetDiscount(" 10+5 ", DiscountModes.Additive);
        price.SetValidity(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Equal((customer, product, "EUR"), (price.CustomerId, price.ProductId, price.Currency));
        Assert.Equal((7.5m, "10+5", DiscountModes.Additive), (price.FixedPrice, price.DiscountCascade, price.DiscountMode));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (price.ValidFrom, price.ValidTo));
        price.SetFixedPrice(null);
        price.SetDiscount(null, null);
        price.SetValidity(null, null);
        Assert.Null(price.FixedPrice);
        Assert.Null(price.DiscountCascade);
        Assert.Equal(DiscountModes.Multiplicative, price.DiscountMode);
        Assert.Null(price.ValidTo);
    }

    [Fact]
    public void SpecialPrice_RefusesInvalidValues()
    {
        var price = new CustomerSpecialPrice(Customer, Product, "CHF");

        Assert.Throws<ArgumentOutOfRangeException>(() => price.SetFixedPrice(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => price.SetDiscount("10", "BOGUS"));
        Assert.Throws<ArgumentOutOfRangeException>(() => price.SetDiscount("x+y", null));
        var reversed = Assert.Throws<BusinessRuleViolationException>(() => price.SetValidity(new DateOnly(2026, 5, 1), new DateOnly(2026, 4, 1)));
        Assert.Equal(CustomerSpecialPrice.InvalidValidityCode, reversed.Code);
    }

    [Fact]
    public void MarginPolicy_StartsBlockingOnTheLastPurchaseCost()
    {
        var policy = new MarginPolicy(MarginScopes.Global, 20m);

        Assert.Equal((MarginScopes.Global, 20m, MarginCostBases.LastPurchaseCost, true), (policy.Scope, policy.MinMarginPercent, policy.CostBasis, policy.BlockOnViolation));
        Assert.Null(policy.ScopeId);
        Assert.Null(policy.RequiresApprovalRole);
        policy.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, policy.TenantId);
    }

    [Fact]
    public void MarginPolicy_Setters_ChangeThePolicy()
    {
        var policy = new MarginPolicy(MarginScopes.Global, 20m);
        var scope = Guid.NewGuid();

        policy.SetScope(MarginScopes.PriceList, scope);
        policy.SetMinMargin(-100m);
        policy.SetEnforcement(MarginCostBases.AverageCost, blockOnViolation: false, " sales_manager ");

        Assert.Equal((MarginScopes.PriceList, scope, -100m), (policy.Scope, policy.ScopeId, policy.MinMarginPercent));
        Assert.Equal((MarginCostBases.AverageCost, false, "sales_manager"), (policy.CostBasis, policy.BlockOnViolation, policy.RequiresApprovalRole));
        policy.SetEnforcement(null, blockOnViolation: true, approvalRole: null);
        Assert.Equal((MarginCostBases.LastPurchaseCost, true, null), (policy.CostBasis, policy.BlockOnViolation, policy.RequiresApprovalRole));
    }

    [Fact]
    public void MarginPolicy_RefusesInvalidValues()
    {
        var policy = new MarginPolicy(MarginScopes.Product, 0m);

        Assert.Throws<ArgumentOutOfRangeException>(() => new MarginPolicy("SHOP", 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new MarginPolicy(MarginScopes.Global, 100.01m));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.SetScope("SHOP", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.SetMinMargin(-100.01m));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.SetEnforcement("GUESS", blockOnViolation: true, approvalRole: null));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.SetEnforcement(null, blockOnViolation: true, new string('r', 41)));
    }

    [Theory]
    [InlineData("GLOBAL", true)]
    [InlineData("CATEGORY", true)]
    [InlineData("PRODUCT", true)]
    [InlineData("PRICE_LIST", true)]
    [InlineData("global", false)]
    [InlineData(null, false)]
    public void MarginScopes_KnowTheScopes(string? scope, bool valid) =>
        Assert.Equal(valid, MarginScopes.IsValid(scope));

    [Theory]
    [InlineData("LAST_PURCHASE_COST", true)]
    [InlineData("AVERAGE_COST", true)]
    [InlineData("average_cost", false)]
    [InlineData(null, false)]
    public void MarginCostBases_KnowTheBases(string? basis, bool valid) =>
        Assert.Equal(valid, MarginCostBases.IsValid(basis));

    [Fact]
    public void PriceListHistory_IsAnAuditRowOfTheTenant()
    {
        var tenant = Guid.NewGuid();
        var row = new PriceListHistory { Reason = PriceListHistory.DeletedReason, EffectiveAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) };

        row.AssignTenant(tenant);

        Assert.Equal(tenant, row.TenantId);
        Assert.Equal("deleted", row.Reason);
    }

    [Fact]
    public void PriceListItem_Reprice_ChangesTheProductAndThePrice()
    {
        var item = new PriceListItem(Guid.NewGuid(), tenantId: null, Product, 5m);
        var product = Guid.NewGuid();

        item.Reprice(product, 7.25m);

        Assert.Equal((product, 7.25m), (item.ProductId, item.Price));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.Reprice(product, -0.01m));
        Assert.Equal(7.25m, item.Price);
    }
}
