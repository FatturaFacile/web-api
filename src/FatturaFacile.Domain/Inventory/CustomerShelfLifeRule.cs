// <copyright file="CustomerShelfLifeRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A customer or sales channel minimum residual shelf-life agreement (table "customer_shelf_life_rules"): how much of the shelf life of
/// a lot must be left when it is sold, scoped to a customer or a channel and optionally narrowed to an item or an item category.
/// </summary>
public sealed class CustomerShelfLifeRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The enforcement mode that refuses a sale of a lot with too little shelf life.
    /// </summary>
    public const string HardBlock = "hard_block";

    /// <summary>
    /// The enforcement mode that warns and lets the user override (the default).
    /// </summary>
    public const string WarnWithOverride = "warn_with_override";

    /// <summary>
    /// The reference date of the order date.
    /// </summary>
    public const string OrderDate = "order_date";

    /// <summary>
    /// The reference date of the shipment date (the default).
    /// </summary>
    public const string ShipmentDate = "shipment_date";

    /// <summary>
    /// The reference date of the delivery date.
    /// </summary>
    public const string DeliveryDate = "delivery_date";

    /// <summary>
    /// The largest number of residual days a rule can ask for.
    /// </summary>
    public const int MaxResidualDays = 36500;

    /// <summary>
    /// The largest priority (and the absolute value of the smallest).
    /// </summary>
    public const int MaxPriority = 1000;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The enforcement modes.
    /// </summary>
    public static readonly IReadOnlyList<string> EnforcementModes = [HardBlock, WarnWithOverride];

    /// <summary>
    /// The reference dates.
    /// </summary>
    public static readonly IReadOnlyList<string> ReferenceDates = [OrderDate, ShipmentDate, DeliveryDate];

    /// <summary>
    /// The sales channels.
    /// </summary>
    public static readonly IReadOnlyList<string> SalesChannels = ["GDO", "PHARMA", "HORECA", "B2B", "RETAIL"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer the rule applies to, if any.
    /// </summary>
    public Guid? CustomerId { get; private set; }

    /// <summary>
    /// Gets the sales channel the rule applies to, if any.
    /// </summary>
    public string? SalesChannel { get; private set; }

    /// <summary>
    /// Gets the item the rule is narrowed to, if any.
    /// </summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>
    /// Gets the item category the rule is narrowed to, if any.
    /// </summary>
    public Guid? StockItemCategoryId { get; private set; }

    /// <summary>
    /// Gets the minimum residual days, if any.
    /// </summary>
    public int? MinResidualDays { get; private set; }

    /// <summary>
    /// Gets the minimum residual percent of the shelf life, if any.
    /// </summary>
    public decimal? MinResidualPercent { get; private set; }

    /// <summary>
    /// Gets the enforcement mode.
    /// </summary>
    public string EnforcementMode { get; private set; } = WarnWithOverride;

    /// <summary>
    /// Gets the reference date the residual shelf life is measured at.
    /// </summary>
    public string ReferenceDateType { get; private set; } = ShipmentDate;

    /// <summary>
    /// Gets the priority (the higher one is listed first).
    /// </summary>
    public int Priority { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rule is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the notes, if any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the specificity tier (1 is the most specific): customer and item, customer and category, customer, channel and item,
    /// channel and category, channel.
    /// </summary>
    public int SpecificityTier => (CustomerId, StockItemId, StockItemCategoryId) switch
    {
        (not null, not null, _) => 1,
        (not null, null, not null) => 2,
        (not null, null, null) => 3,
        (null, not null, _) => 4,
        (null, null, not null) => 5,
        _ => 6,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets who the rule applies to.
    /// </summary>
    /// <param name="customerId">The customer, or <see langword="null"/>.</param>
    /// <param name="salesChannel">The sales channel, or <see langword="null"/>.</param>
    public void ApplyTo(Guid? customerId, string? salesChannel)
    {
        CustomerId = customerId;
        SalesChannel = salesChannel;
    }

    /// <summary>
    /// Narrows the rule to an item or an item category.
    /// </summary>
    /// <param name="stockItemId">The item, or <see langword="null"/>.</param>
    /// <param name="stockItemCategoryId">The item category, or <see langword="null"/>.</param>
    public void Narrow(Guid? stockItemId, Guid? stockItemCategoryId)
    {
        StockItemId = stockItemId;
        StockItemCategoryId = stockItemCategoryId;
    }

    /// <summary>
    /// Sets the minimum residual shelf life.
    /// </summary>
    /// <param name="days">The minimum residual days, or <see langword="null"/>.</param>
    /// <param name="percent">The minimum residual percent, or <see langword="null"/>.</param>
    public void Require(int? days, decimal? percent)
    {
        MinResidualDays = days;
        MinResidualPercent = percent;
    }

    /// <summary>
    /// Sets how the rule is enforced and which date the residual shelf life is measured at.
    /// </summary>
    /// <param name="enforcementMode">The enforcement mode.</param>
    /// <param name="referenceDateType">The reference date.</param>
    public void Enforce(string enforcementMode, string referenceDateType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(enforcementMode);
        ArgumentException.ThrowIfNullOrWhiteSpace(referenceDateType);
        EnforcementMode = enforcementMode;
        ReferenceDateType = referenceDateType;
    }

    /// <summary>
    /// Sets the priority, the active flag and the notes.
    /// </summary>
    /// <param name="priority">The priority.</param>
    /// <param name="isActive">Whether the rule is active.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void Configure(int priority, bool isActive, string? notes)
    {
        Priority = priority;
        IsActive = isActive;
        Notes = notes;
    }
}
