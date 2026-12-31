// <copyright file="RetailPromotion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>A POS promotion: percentage or fixed amount off, or buy X get Y, limited by period, weekdays, time window and minimum.</summary>
public sealed class RetailPromotion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique among the live promotions.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind.</summary>
    public string Type { get; set; } = RetailPromotionTypes.Percentage;

    /// <summary>Gets or sets the percentage or amount off.</summary>
    public decimal Value { get; set; }

    /// <summary>Gets or sets the product the promotion is limited to.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the units to buy.</summary>
    public int? BuyQuantity { get; set; }

    /// <summary>Gets or sets the units given away.</summary>
    public int? GetQuantity { get; set; }

    /// <summary>Gets or sets the smallest net subtotal it applies to.</summary>
    public decimal? MinSubtotal { get; set; }

    /// <summary>Gets or sets the start of the period (UTC).</summary>
    public DateTime? StartsAt { get; set; }

    /// <summary>Gets or sets the end of the period (UTC).</summary>
    public DateTime? EndsAt { get; set; }

    /// <summary>Gets or sets the ISO weekdays (1 Monday) as a comma separated list; empty for every day.</summary>
    public string Weekdays { get; set; } = string.Empty;

    /// <summary>Gets or sets the start of the daily window, "HH:mm".</summary>
    public string? TimeFrom { get; set; }

    /// <summary>Gets or sets the end of the daily window, "HH:mm".</summary>
    public string? TimeTo { get; set; }

    /// <summary>Gets or sets the priority; the highest applies first.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets a value indicating whether other promotions may work on the same lines.</summary>
    public bool IsStackable { get; set; }

    /// <summary>Gets or sets a value indicating whether the promotion is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
