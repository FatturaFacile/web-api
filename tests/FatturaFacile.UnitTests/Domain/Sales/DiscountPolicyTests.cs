// <copyright file="DiscountPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DiscountPolicyTests
{
    [Fact]
    public void New_StartsActiveStackableAndNotAutoApplied()
    {
        var policy = new DiscountPolicy(" SPRING ", " Spring sale ");

        Assert.Equal(("SPRING", "Spring sale"), (policy.Code, policy.Name));
        Assert.Equal((DiscountTypes.Percentage, 0m, 0m, 0m), (policy.DiscountType, policy.Value, policy.MinOrderAmount, policy.MinQuantity));
        Assert.Equal((true, DiscountPolicy.DefaultPriority, true, false), (policy.IsActive, policy.Priority, policy.IsStackable, policy.AutoApply));
        Assert.Null(policy.ContactId);
        Assert.Null(policy.TenantId);
    }

    [Theory]
    [InlineData("", "Name")]
    [InlineData("CODE", " ")]
    public void New_RequiresACodeAndAName(string code, string name) =>
        Assert.Throws<ArgumentException>(() => new DiscountPolicy(code, name));

    [Fact]
    public void New_RejectsALongCode() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPolicy(new string('c', DiscountPolicy.CodeMaxLength + 1), "Name"));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var policy = new DiscountPolicy("A", "A");

        policy.AssignTenant(tenant);

        Assert.Equal(tenant, policy.TenantId);
    }

    [Fact]
    public void Rename_ReplacesTheCodeAndTheName()
    {
        var policy = new DiscountPolicy("A", "A");

        policy.Rename("B", "Bee");

        Assert.Equal(("B", "Bee"), (policy.Code, policy.Name));
    }

    [Fact]
    public void SetDiscount_StoresTheTypeAndTheValue()
    {
        var policy = new DiscountPolicy("A", "A");

        policy.SetDiscount(DiscountTypes.FixedAmount, 4.5m);

        Assert.Equal((DiscountTypes.FixedAmount, 4.5m), (policy.DiscountType, policy.Value));
    }

    [Fact]
    public void SetDiscount_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentException>(() => new DiscountPolicy("A", "A").SetDiscount("bogus", 1m));

    [Theory]
    [InlineData(-1)]
    [InlineData(1_000_000_000)]
    public void SetDiscount_RejectsAValueOutOfRange(int value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPolicy("A", "A").SetDiscount(DiscountTypes.Percentage, value));

    [Fact]
    public void SetThresholds_StoresTheMinimums()
    {
        var policy = new DiscountPolicy("A", "A");

        policy.SetThresholds(100m, 5m);

        Assert.Equal((100m, 5m), (policy.MinOrderAmount, policy.MinQuantity));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void SetThresholds_RejectsNegativeValues(int amount, int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPolicy("A", "A").SetThresholds(amount, quantity));

    [Fact]
    public void SetValidity_StoresThePeriodAndAllowsOpenEnds()
    {
        var policy = new DiscountPolicy("A", "A");

        policy.SetValidity(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)), (policy.ValidFrom!.Value, policy.ValidTo!.Value));

        policy.SetValidity(null, null);
        Assert.Null(policy.ValidFrom);
        Assert.Null(policy.ValidTo);

        policy.SetValidity(null, new DateOnly(2026, 1, 31));
        Assert.Null(policy.ValidFrom);
    }

    [Fact]
    public void SetValidity_RejectsAnEndBeforeTheStart() =>
        Assert.Throws<ArgumentException>(() => new DiscountPolicy("A", "A").SetValidity(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1)));

    [Fact]
    public void SetBehavior_StoresTheFlags()
    {
        var policy = new DiscountPolicy("A", "A");

        policy.SetBehavior(isActive: false, priority: 5, isStackable: false, autoApply: true);

        Assert.Equal((false, 5, false, true), (policy.IsActive, policy.Priority, policy.IsStackable, policy.AutoApply));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(DiscountPolicy.MaxPriority + 1)]
    public void SetBehavior_RejectsAPriorityOutOfRange(int priority) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DiscountPolicy("A", "A").SetBehavior(true, priority, true, false));

    [Fact]
    public void LimitToContact_StoresAndClearsTheCustomer()
    {
        var contact = Guid.NewGuid();
        var policy = new DiscountPolicy("A", "A");

        policy.LimitToContact(contact);
        Assert.Equal(contact, policy.ContactId);

        policy.LimitToContact(null);
        Assert.Null(policy.ContactId);
    }

    [Theory]
    [InlineData("percentage", true)]
    [InlineData("fixed_amount", true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void DiscountTypes_RecognizesTheValidTypes(string? value, bool expected) =>
        Assert.Equal(expected, DiscountTypes.IsValid(value));
}
