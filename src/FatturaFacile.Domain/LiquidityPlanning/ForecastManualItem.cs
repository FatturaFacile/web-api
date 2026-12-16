// <copyright file="ForecastManualItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>
/// A manual forecast item: an assumption of the CFO (a certain, probable or estimated flow) projected like the flows read from the
/// ledgers, once or every week, month, quarter or year until its end date. The Laravel table "lp_manual_items".
/// </summary>
public sealed class ForecastManualItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the reliability tier (see <see cref="LiquidityLookups.Tiers"/>).</summary>
    public string Tier { get; set; } = "certain";

    /// <summary>Gets or sets the category (see <see cref="LiquidityLookups.Categories"/>).</summary>
    public string Category { get; set; } = "other";

    /// <summary>Gets or sets the direction, inflow or outflow.</summary>
    public string Direction { get; set; } = "inflow";

    /// <summary>Gets or sets the amount, always positive.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the first occurrence.</summary>
    public DateOnly FirstDate { get; set; }

    /// <summary>Gets or sets how often it repeats (see <see cref="LiquidityLookups.Frequencies"/>).</summary>
    public string Frequency { get; set; } = "once";

    /// <summary>Gets or sets the last day it can occur, or null when it never ends.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the item enters the projection.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
