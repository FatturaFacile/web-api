// <copyright file="DiscountPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A discount policy or promotion of the sales cycle (table "discount_policies"): a header discount, optional thresholds,
/// a validity period, a priority and the rules (<see cref="DiscountPolicyRule"/>) that make it apply to products, customers
/// or customer groups.
/// </summary>
/// <param name="code">The code, unique inside the tenant.</param>
/// <param name="name">The name.</param>
public sealed class DiscountPolicy(string code, string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The priority of a policy created without one.
    /// </summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// The highest priority number a request may send.
    /// </summary>
    public const int MaxPriority = 100_000;

    /// <summary>
    /// The highest value a request may send.
    /// </summary>
    public const decimal MaxValue = 999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; private set; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the kind of the header discount (see <see cref="DiscountTypes"/>).
    /// </summary>
    public string DiscountType { get; private set; } = DiscountTypes.Percentage;

    /// <summary>
    /// Gets the header discount: a percentage or an amount per unit, by <see cref="DiscountType"/>.
    /// </summary>
    public decimal Value { get; private set; }

    /// <summary>
    /// Gets the minimum order amount the policy needs (zero for none).
    /// </summary>
    public decimal MinOrderAmount { get; private set; }

    /// <summary>
    /// Gets the minimum line quantity the policy needs (zero for none).
    /// </summary>
    public decimal MinQuantity { get; private set; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the policy can apply.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the priority (the lower number applies first).
    /// </summary>
    public int Priority { get; private set; } = DefaultPriority;

    /// <summary>
    /// Gets a value indicating whether other policies can apply together with this one.
    /// </summary>
    public bool IsStackable { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the policy applies by itself, without being named on a document.
    /// </summary>
    public bool AutoApply { get; private set; }

    /// <summary>
    /// Gets the only customer the policy is open to, when it is limited to one.
    /// </summary>
    public Guid? ContactId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the code and the name.
    /// </summary>
    /// <param name="newCode">The code.</param>
    /// <param name="newName">The name.</param>
    public void Rename(string newCode, string newName)
    {
        Code = CatalogText.Required(newCode, CodeMaxLength, nameof(newCode));
        Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));
    }

    /// <summary>
    /// Sets the header discount.
    /// </summary>
    /// <param name="type">The kind of discount (see <see cref="DiscountTypes"/>).</param>
    /// <param name="value">The percentage or the amount per unit (not negative, at most <see cref="MaxValue"/>).</param>
    /// <exception cref="ArgumentException">The type is not valid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The value is out of range.</exception>
    public void SetDiscount(string type, decimal value)
    {
        if (!DiscountTypes.IsValid(type))
        {
            throw new ArgumentException("The discount type is not valid.", nameof(type));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxValue);
        DiscountType = type;
        Value = value;
    }

    /// <summary>
    /// Sets the thresholds the policy needs.
    /// </summary>
    /// <param name="minOrderAmount">The minimum order amount (not negative).</param>
    /// <param name="minQuantity">The minimum line quantity (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">A threshold is negative.</exception>
    public void SetThresholds(decimal minOrderAmount, decimal minQuantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minOrderAmount);
        ArgumentOutOfRangeException.ThrowIfNegative(minQuantity);
        MinOrderAmount = minOrderAmount;
        MinQuantity = minQuantity;
    }

    /// <summary>
    /// Sets the validity period.
    /// </summary>
    /// <param name="validFrom">The first day, or <see langword="null"/> for no start.</param>
    /// <param name="validTo">The last day, or <see langword="null"/> for no end.</param>
    /// <exception cref="ArgumentException">The end is before the start.</exception>
    public void SetValidity(DateOnly? validFrom, DateOnly? validTo)
    {
        if (validFrom is { } from && validTo is { } to && to < from)
        {
            throw new ArgumentException("The end of the validity cannot be before its start.", nameof(validTo));
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <summary>
    /// Sets the behavior flags of the policy.
    /// </summary>
    /// <param name="isActive">Whether the policy can apply.</param>
    /// <param name="priority">The priority (0 to <see cref="MaxPriority"/>).</param>
    /// <param name="isStackable">Whether other policies can apply together with this one.</param>
    /// <param name="autoApply">Whether the policy applies without being named.</param>
    /// <exception cref="ArgumentOutOfRangeException">The priority is out of range.</exception>
    public void SetBehavior(bool isActive, int priority, bool isStackable, bool autoApply)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(priority);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(priority, MaxPriority);
        IsActive = isActive;
        Priority = priority;
        IsStackable = isStackable;
        AutoApply = autoApply;
    }

    /// <summary>
    /// Limits the policy to one customer.
    /// </summary>
    /// <param name="contactId">The customer, or <see langword="null"/> for every customer.</param>
    public void LimitToContact(Guid? contactId) => ContactId = contactId;
}
