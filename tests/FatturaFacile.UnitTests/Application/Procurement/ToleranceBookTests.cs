// <copyright file="ToleranceBookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ToleranceBookTests
{
    private static readonly MatchTolerance Defaults = new(1m, 1m, 1m, 1m);

    [Fact]
    public void Resolve_WithoutARule_ReturnsTheDefaults() =>
        Assert.Same(Defaults, new ToleranceBook([], Defaults, null).Resolve(null, InvoiceMatchTypes.ThreeWay, "EUR"));

    [Fact]
    public void Resolve_PrefersTheMoreSpecificScope()
    {
        var supplier = Guid.NewGuid();
        var tenant = Rule(ToleranceScopes.Tenant, percent: 2m);
        var bySupplier = Rule(ToleranceScopes.Supplier, supplier, percent: 7m);

        var resolved = new ToleranceBook([tenant, bySupplier], Defaults, supplier).Resolve(null, InvoiceMatchTypes.ThreeWay, "EUR");

        Assert.Equal(7m, resolved.PricePercent);
        Assert.Equal(bySupplier.Id, resolved.RuleId);
        Assert.Equal(ToleranceScopes.Supplier, resolved.Source);
    }

    [Fact]
    public void Resolve_BreaksTiesByPriority()
    {
        var first = Rule(ToleranceScopes.Tenant, priority: 1, percent: 3m);
        var second = Rule(ToleranceScopes.Tenant, priority: 2, percent: 9m);

        Assert.Equal(3m, new ToleranceBook([second, first], Defaults, null).Resolve(null, InvoiceMatchTypes.ThreeWay, null).PricePercent);
    }

    [Fact]
    public void Resolve_SkipsRulesThatDoNotApply()
    {
        var supplier = Guid.NewGuid();
        var rules = new[]
        {
            Rule(ToleranceScopes.Supplier, Guid.NewGuid()),
            Rule(ToleranceScopes.Supplier, supplier: null),
            Rule(ToleranceScopes.ItemCategory, category: "Steel"),
            Rule(ToleranceScopes.Tenant, matchType: InvoiceMatchTypes.TwoWay),
            Rule(ToleranceScopes.Tenant, currency: "CHF"),
            Rule("unknown"),
        };

        var resolved = new ToleranceBook(rules, Defaults, supplier).Resolve("Wood", InvoiceMatchTypes.ThreeWay, "EUR");

        Assert.Same(Defaults, resolved);
    }

    [Fact]
    public void Resolve_MatchesCategoriesAndCurrenciesIgnoringCase()
    {
        var category = Rule(ToleranceScopes.ItemCategory, category: "steel", currency: "eur", percent: 4m);

        Assert.Equal(4m, new ToleranceBook([category], Defaults, null).Resolve("STEEL", InvoiceMatchTypes.ThreeWay, "EUR").PricePercent);
    }

    [Fact]
    public void Resolve_AppliesAScopeRuleWhenEveryItsDimensionFits()
    {
        var supplier = Guid.NewGuid();
        var combined = Rule(ToleranceScopes.Rule, supplier, "steel", priority: 10, percent: 8m);
        var generic = Rule(ToleranceScopes.Rule, percent: 6m);

        Assert.Equal(8m, new ToleranceBook([generic, combined], Defaults, supplier).Resolve("steel", InvoiceMatchTypes.ThreeWay, null).PricePercent);
        Assert.Equal(6m, new ToleranceBook([generic, combined], Defaults, supplier).Resolve("wood", InvoiceMatchTypes.ThreeWay, null).PricePercent);
    }

    private static InvoiceMatchToleranceRule Rule(string scope, Guid? supplier = null, string? category = null, string? matchType = null, string? currency = null, int priority = 100, decimal percent = 5m)
    {
        var rule = new InvoiceMatchToleranceRule(new ToleranceRuleSettings("Rule", scope, supplier, category, matchType, priority, percent, 0m, 0m, 0m, currency, true, null));
        rule.AssignTenant(Guid.NewGuid());
        return rule;
    }
}
