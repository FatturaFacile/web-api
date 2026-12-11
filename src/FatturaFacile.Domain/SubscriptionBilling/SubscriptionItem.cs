// <copyright file="SubscriptionItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A line of a subscription (table "sub_subscription_items"): the plan itself, an add-on, a retainer, a lease, a charge or a usage
/// meter, with its quantity, unit price, discount and recurring subtotal.
/// </summary>
public sealed class SubscriptionItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionItem"/> class.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="itemType">The kind of line, see <see cref="SubscriptionItemTypes"/>.</param>
    /// <param name="description">The description, cut to 255 characters.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    public SubscriptionItem(Guid subscriptionId, string itemType, string description, decimal quantity, decimal unitPrice)
    {
        ArgumentNullException.ThrowIfNull(description);
        SubscriptionId = subscriptionId;
        ItemType = string.Equals(itemType, SubscriptionItemTypes.Plan, StringComparison.Ordinal) || SubscriptionItemTypes.Lines.Contains(itemType, StringComparer.Ordinal) ? itemType : throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Unknown item type.");
        Description = CatalogText.Required(description.Length > DescriptionMaxLength ? description[..DescriptionMaxLength] : description, DescriptionMaxLength, nameof(description));
        Quantity = SubscriptionMoney.Round4(quantity);
        UnitPrice = SubscriptionMoney.Round4(unitPrice);
        PriceFactor = 1m;
    }

    /// <summary>Initializes a new instance of the <see cref="SubscriptionItem"/> class for the persistence layer.</summary>
    private SubscriptionItem()
    {
        ItemType = SubscriptionItemTypes.Plan;
        Description = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the plan of a plan line.</summary>
    public Guid? PlanId { get; private set; }

    /// <summary>Gets the kind of line.</summary>
    public string ItemType { get; }

    /// <summary>Gets the description.</summary>
    public string Description { get; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; }

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>Gets the VAT rate of the line.</summary>
    public decimal? TaxRate { get; private set; }

    /// <summary>Gets the factor the renewals apply to the price.</summary>
    public decimal PriceFactor { get; }

    /// <summary>Gets the recurring amount of one period.</summary>
    public decimal SubtotalRecurring { get; private set; }

    /// <summary>Gets the usage metric of a usage meter.</summary>
    public Guid? MetricId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Links the line to the plan it prices.</summary>
    /// <param name="planId">The plan.</param>
    public void LinkPlan(Guid planId) => PlanId = planId;

    /// <summary>Sets the discount, the VAT rate and the usage metric of the line.</summary>
    /// <param name="discountPercentage">The discount in percent.</param>
    /// <param name="taxRate">The VAT rate, or <see langword="null"/>.</param>
    /// <param name="metricId">The usage metric, or <see langword="null"/>.</param>
    public void Adjust(decimal discountPercentage, decimal? taxRate, Guid? metricId)
    {
        DiscountPercentage = SubscriptionMoney.Round2(discountPercentage);
        TaxRate = taxRate is { } rate ? SubscriptionMoney.Round2(rate) : null;
        MetricId = metricId;
    }

    /// <summary>Stores the recurring amount of one period.</summary>
    /// <param name="subtotal">The amount.</param>
    public void SetSubtotal(decimal subtotal) => SubtotalRecurring = SubscriptionMoney.Round2(subtotal);
}
