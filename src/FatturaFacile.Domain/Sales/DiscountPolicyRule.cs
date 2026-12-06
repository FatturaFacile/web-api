// <copyright file="DiscountPolicyRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A rule of a <see cref="DiscountPolicy"/> (table "discount_policy_rules"): it targets a product, a customer or a customer
/// group and adds its own discount when the line quantity reaches its threshold. The tenant is copied from the policy.
/// </summary>
/// <param name="discountPolicyId">The owning policy.</param>
public sealed class DiscountPolicyRule(Guid discountPolicyId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning policy.
    /// </summary>
    public Guid DiscountPolicyId { get; } = discountPolicyId;

    /// <summary>
    /// Gets the product the rule targets, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the customer group the rule targets, when any (customer groups are owned by a later slice).
    /// </summary>
    public Guid? CustomerGroupId { get; private set; }

    /// <summary>
    /// Gets the customer the rule targets, when any.
    /// </summary>
    public Guid? ContactId { get; private set; }

    /// <summary>
    /// Gets the line quantity the rule needs.
    /// </summary>
    public decimal MinThreshold { get; private set; }

    /// <summary>
    /// Gets the percentage the rule adds.
    /// </summary>
    public decimal DiscountPercent { get; private set; }

    /// <summary>
    /// Gets the amount per unit the rule adds.
    /// </summary>
    public decimal DiscountFixedAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rule targets a product, a customer or a customer group.
    /// </summary>
    public bool HasTarget => ProductId is not null || CustomerGroupId is not null || ContactId is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets what the rule targets.
    /// </summary>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    /// <param name="customerGroupId">The customer group, or <see langword="null"/>.</param>
    /// <param name="contactId">The customer, or <see langword="null"/>.</param>
    public void SetTargets(Guid? productId, Guid? customerGroupId, Guid? contactId)
    {
        ProductId = productId;
        CustomerGroupId = customerGroupId;
        ContactId = contactId;
    }

    /// <summary>
    /// Sets the threshold and the discount of the rule.
    /// </summary>
    /// <param name="minThreshold">The line quantity the rule needs (not negative).</param>
    /// <param name="discountPercent">The percentage added (0 to 100).</param>
    /// <param name="discountFixedAmount">The amount per unit added (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">A value is out of range.</exception>
    public void SetDiscount(decimal minThreshold, decimal discountPercent, decimal discountFixedAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minThreshold);
        ArgumentOutOfRangeException.ThrowIfNegative(discountPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercent, 100m);
        ArgumentOutOfRangeException.ThrowIfNegative(discountFixedAmount);
        MinThreshold = minThreshold;
        DiscountPercent = discountPercent;
        DiscountFixedAmount = discountFixedAmount;
    }
}
