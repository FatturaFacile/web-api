// <copyright file="DiscountPolicyRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DiscountPolicyRuleTests
{
    [Fact]
    public void New_StartsWithoutTargetsAndWithZeroDiscounts()
    {
        var policy = Guid.NewGuid();

        var rule = new DiscountPolicyRule(policy);

        Assert.Equal(policy, rule.DiscountPolicyId);
        Assert.False(rule.HasTarget);
        Assert.Equal((0m, 0m, 0m), (rule.MinThreshold, rule.DiscountPercent, rule.DiscountFixedAmount));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var rule = new DiscountPolicyRule(Guid.NewGuid());

        rule.AssignTenant(tenant);

        Assert.Equal(tenant, rule.TenantId);
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void SetTargets_MakesTheRuleTargeted(bool product, bool group, bool contact)
    {
        var rule = new DiscountPolicyRule(Guid.NewGuid());

        rule.SetTargets(product ? Guid.NewGuid() : null, group ? Guid.NewGuid() : null, contact ? Guid.NewGuid() : null);

        Assert.True(rule.HasTarget);
        Assert.Equal(product, rule.ProductId is not null);
        Assert.Equal(group, rule.CustomerGroupId is not null);
        Assert.Equal(contact, rule.ContactId is not null);
    }

    [Fact]
    public void SetDiscount_StoresTheThresholdAndTheDiscounts()
    {
        var rule = new DiscountPolicyRule(Guid.NewGuid());

        rule.SetDiscount(10m, 5m, 2m);

        Assert.Equal((10m, 5m, 2m), (rule.MinThreshold, rule.DiscountPercent, rule.DiscountFixedAmount));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 101, 0)]
    [InlineData(0, 0, -1)]
    public void SetDiscount_RejectsValuesOutOfRange(int threshold, int percent, int fixedAmount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPolicyRule(Guid.NewGuid()).SetDiscount(threshold, percent, fixedAmount));
}
