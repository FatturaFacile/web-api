// <copyright file="SalesPriceEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sales.Pricing;

public sealed class SalesPriceEngineTests
{
    private static readonly Guid Product = Guid.NewGuid();
    private static readonly ListPriceQuote List = new(100m, "price_list", null);

    [Fact]
    public void Determine_RequiresItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SalesPriceEngine.Determine(null!, [], Context()));
        Assert.Throws<ArgumentNullException>(() => SalesPriceEngine.Determine(List, null!, Context()));
        Assert.Throws<ArgumentNullException>(() => SalesPriceEngine.Determine(List, [], null!));
    }

    [Fact]
    public void Determine_WithoutPoliciesKeepsTheListPrice()
    {
        var priceList = Guid.NewGuid();

        var price = SalesPriceEngine.Determine(new ListPriceQuote(100m, "price_list", priceList), [], Context());

        Assert.Equal((100m, "price_list", priceList, 100m), (price.ListPrice, price.PriceSource, price.PriceListId, price.UnitPrice));
        Assert.Equal((0m, 0m, 100m), (price.DiscountPercentage, price.FixedDiscountPerUnit, price.NetUnitPrice));
        Assert.Empty(price.AppliedDiscounts);
    }

    [Fact]
    public void Determine_AppliesAPercentagePolicy()
    {
        var price = SalesPriceEngine.Determine(List, [Candidate(Policy("A", DiscountTypes.Percentage, 10m))], Context());

        Assert.Equal((100m, 10m, 0m, 90m), (price.UnitPrice, price.DiscountPercentage, price.FixedDiscountPerUnit, price.NetUnitPrice));
        var applied = Assert.Single(price.AppliedDiscounts);
        Assert.Equal(("A", 10m, 0m, false), (applied.Code, applied.Percentage, applied.FixedAmountPerUnit, applied.Explicit));
    }

    [Fact]
    public void Determine_AppliesAFixedAmountPolicyToTheUnitPrice()
    {
        var price = SalesPriceEngine.Determine(List, [Candidate(Policy("A", DiscountTypes.FixedAmount, 5m))], Context());

        Assert.Equal((95m, 0m, 5m, 95m), (price.UnitPrice, price.DiscountPercentage, price.FixedDiscountPerUnit, price.NetUnitPrice));
    }

    [Fact]
    public void Determine_NeverGoesBelowZeroOrAboveHundredPercent()
    {
        var price = SalesPriceEngine.Determine(
            List,
            [Candidate(Policy("A", DiscountTypes.FixedAmount, 500m)), Candidate(Policy("B", DiscountTypes.Percentage, 150m, priority: 2))],
            Context());

        Assert.Equal((0m, 100m, 0m), (price.UnitPrice, price.DiscountPercentage, price.NetUnitPrice));
    }

    [Fact]
    public void Determine_StacksPercentagesMultiplicatively()
    {
        var price = SalesPriceEngine.Determine(
            List,
            [Candidate(Policy("A", DiscountTypes.Percentage, 10m)), Candidate(Policy("B", DiscountTypes.Percentage, 10m, priority: 2))],
            Context());

        Assert.Equal((19m, 81m), (price.DiscountPercentage, price.NetUnitPrice));
        Assert.Equal(2, price.AppliedDiscounts.Count);
    }

    [Fact]
    public void Determine_OrdersByPriorityThenCode()
    {
        var price = SalesPriceEngine.Determine(
            List,
            [
                Candidate(Policy("C", DiscountTypes.Percentage, 1m, priority: 2)),
                Candidate(Policy("B", DiscountTypes.Percentage, 1m, priority: 1)),
                Candidate(Policy("A", DiscountTypes.Percentage, 1m, priority: 1)),
            ],
            Context());

        Assert.Equal(["A", "B", "C"], price.AppliedDiscounts.Select(d => d.Code));
    }

    [Fact]
    public void Determine_StopsAtTheFirstNonStackablePolicy()
    {
        var price = SalesPriceEngine.Determine(
            List,
            [
                Candidate(Policy("A", DiscountTypes.Percentage, 10m, stackable: false)),
                Candidate(Policy("B", DiscountTypes.Percentage, 10m, priority: 2)),
            ],
            Context());

        Assert.Equal(["A"], price.AppliedDiscounts.Select(d => d.Code));
    }

    [Fact]
    public void Determine_SkipsANonStackablePolicyThatComesAfterAnother()
    {
        var price = SalesPriceEngine.Determine(
            List,
            [
                Candidate(Policy("A", DiscountTypes.Percentage, 10m)),
                Candidate(Policy("B", DiscountTypes.Percentage, 50m, priority: 2, stackable: false)),
                Candidate(Policy("C", DiscountTypes.Percentage, 10m, priority: 3)),
            ],
            Context());

        Assert.Equal(["A", "C"], price.AppliedDiscounts.Select(d => d.Code));
    }

    [Fact]
    public void Determine_SkipsAPolicyBelowItsMinimumQuantity()
    {
        var policy = Policy("A", DiscountTypes.Percentage, 10m);
        policy.SetThresholds(0m, 5m);

        Assert.Empty(SalesPriceEngine.Determine(List, [Candidate(policy)], Context(quantity: 4m)).AppliedDiscounts);
        Assert.Single(SalesPriceEngine.Determine(List, [Candidate(policy)], Context(quantity: 5m)).AppliedDiscounts);
    }

    [Fact]
    public void Determine_SkipsAPolicyBelowItsMinimumOrderAmountOrWithoutOne()
    {
        var policy = Policy("A", DiscountTypes.Percentage, 10m);
        policy.SetThresholds(500m, 0m);

        Assert.Empty(SalesPriceEngine.Determine(List, [Candidate(policy)], Context(orderAmount: 499m)).AppliedDiscounts);
        Assert.Empty(SalesPriceEngine.Determine(List, [Candidate(policy)], Context(orderAmount: null)).AppliedDiscounts);
        Assert.Single(SalesPriceEngine.Determine(List, [Candidate(policy)], Context(orderAmount: 500m)).AppliedDiscounts);
    }

    [Fact]
    public void Determine_AddsTheMatchingRulesToThePolicy()
    {
        var policy = Policy("A", DiscountTypes.Percentage, 5m);
        var rule = Rule(policy, product: Product, percent: 3m, fixedAmount: 2m);

        var price = SalesPriceEngine.Determine(List, [Candidate(policy, rule)], Context());

        Assert.Equal((8m, 2m, 98m), (price.DiscountPercentage, price.FixedDiscountPerUnit, price.UnitPrice));
        Assert.Equal(90.16m, price.NetUnitPrice);
    }

    [Fact]
    public void Determine_SkipsAPolicyWhoseRulesDoNotMatch()
    {
        var policy = Policy("A", DiscountTypes.Percentage, 5m);
        var other = Rule(policy, product: Guid.NewGuid(), percent: 3m);

        Assert.Empty(SalesPriceEngine.Determine(List, [Candidate(policy, other)], Context()).AppliedDiscounts);
    }

    [Fact]
    public void Determine_AppliesANamedPolicyEvenWhenNoRuleMatches()
    {
        var policy = Policy("A", DiscountTypes.Percentage, 5m);
        var other = Rule(policy, product: Guid.NewGuid(), percent: 3m);

        var price = SalesPriceEngine.Determine(List, [Candidate(policy, other)], Context(explicitPolicy: policy.Id));

        var applied = Assert.Single(price.AppliedDiscounts);
        Assert.True(applied.Explicit);
        Assert.Equal(5m, price.DiscountPercentage);
    }

    [Fact]
    public void Determine_MatchesRulesOnQuantityAndTargets()
    {
        var (group, contact) = (Guid.NewGuid(), Guid.NewGuid());
        var policy = Policy("A", DiscountTypes.Percentage, 0m);
        var untargeted = Rule(policy, percent: 50m);
        var tooMany = Rule(policy, product: Product, percent: 50m, threshold: 10m);
        var wrongGroup = Rule(policy, group: Guid.NewGuid(), percent: 50m);
        var wrongContact = Rule(policy, contact: Guid.NewGuid(), percent: 50m);
        var everything = Rule(policy, product: Product, group: group, contact: contact, percent: 4m, threshold: 2m);

        var price = SalesPriceEngine.Determine(
            List,
            [Candidate(policy, untargeted, tooMany, wrongGroup, wrongContact, everything)],
            Context(quantity: 3m, contact: contact, group: group));

        Assert.Equal(4m, price.DiscountPercentage);
    }

    private static DiscountPolicy Policy(string code, string type, decimal value, int priority = 1, bool stackable = true)
    {
        var policy = new DiscountPolicy(code, code);
        policy.SetDiscount(type, value);
        policy.SetBehavior(true, priority, stackable, false);
        return policy;
    }

    private static DiscountPolicyRule Rule(
        DiscountPolicy policy,
        Guid? product = null,
        Guid? group = null,
        Guid? contact = null,
        decimal percent = 0m,
        decimal fixedAmount = 0m,
        decimal threshold = 0m)
    {
        var rule = new DiscountPolicyRule(policy.Id);
        rule.SetTargets(product, group, contact);
        rule.SetDiscount(threshold, percent, fixedAmount);
        return rule;
    }

    private static DiscountCandidate Candidate(DiscountPolicy policy, params DiscountPolicyRule[] rules) => new(policy, rules);

    private static SalesLineContext Context(
        decimal quantity = 1m,
        decimal? orderAmount = 0m,
        Guid? explicitPolicy = null,
        Guid? contact = null,
        Guid? group = null) =>
        new(Product, contact, group, quantity, orderAmount, explicitPolicy);
}
