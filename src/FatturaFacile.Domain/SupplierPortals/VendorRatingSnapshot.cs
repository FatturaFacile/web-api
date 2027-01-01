// <copyright file="VendorRatingSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The rating of a supplier as computed at one time.</summary>
public sealed class VendorRatingSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the first day of the window.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the window.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets the trigger: EVENT, SCHEDULED or MANUAL.</summary>
    public string Trigger { get; set; } = string.Empty;

    /// <summary>Gets or sets the key that makes scheduled runs repeatable; empty for manual ones.</summary>
    public string? IdempotencyKey { get; set; }

    /// <summary>Gets or sets the KPI breakdown as JSON.</summary>
    public string Kpis { get; set; } = string.Empty;

    /// <summary>Gets or sets the profile used, as JSON.</summary>
    public string Profile { get; set; } = string.Empty;

    /// <summary>Gets or sets the total score; empty for an unrated supplier.</summary>
    public decimal? TotalScore { get; set; }

    /// <summary>Gets or sets the tier: A, B, C or BLOCKED; empty for an unrated supplier.</summary>
    public string? Tier { get; set; }

    /// <summary>Gets or sets the score of the snapshot before.</summary>
    public decimal? PreviousScore { get; set; }

    /// <summary>Gets or sets the tier of the snapshot before.</summary>
    public string? PreviousTier { get; set; }

    /// <summary>Gets or sets the change of the score.</summary>
    public decimal? ScoreDelta { get; set; }

    /// <summary>Gets or sets the blocking compliance issues as JSON.</summary>
    public string BlockingReasons { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether this is the current rating of the supplier.</summary>
    public bool IsLatest { get; set; }

    /// <summary>Gets or sets when it was computed.</summary>
    public DateTime ComputedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
