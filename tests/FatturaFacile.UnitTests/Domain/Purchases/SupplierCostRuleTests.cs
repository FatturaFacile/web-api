// <copyright file="SupplierCostRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class SupplierCostRuleTests
{
    [Fact]
    public void New_TrimsTheKeyword()
    {
        var supplier = Guid.NewGuid();
        var account = Guid.NewGuid();

        var rule = new SupplierCostRule(supplier, " fuel ", account);

        Assert.Equal((supplier, "fuel", account), (rule.SupplierId, rule.Keyword, rule.CostAccountId));
        Assert.Null(rule.TenantId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void New_AcceptsAGenericRuleWithoutKeyword(string? keyword) =>
        Assert.Null(new SupplierCostRule(Guid.NewGuid(), keyword, Guid.NewGuid()).Keyword);

    [Fact]
    public void New_RejectsAKeywordThatIsTooLong() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierCostRule(Guid.NewGuid(), new string('k', SupplierCostRule.KeywordMaxLength + 1), Guid.NewGuid()));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var rule = new SupplierCostRule(Guid.NewGuid(), null, Guid.NewGuid());
        var tenant = Guid.NewGuid();

        rule.AssignTenant(tenant);

        Assert.Equal(tenant, rule.TenantId);
    }
}
