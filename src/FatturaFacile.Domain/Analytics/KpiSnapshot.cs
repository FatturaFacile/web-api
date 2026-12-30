// <copyright file="KpiSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Analytics;

/// <summary>The value of a heavy indicator on a day, stored by the nightly refresh.</summary>
public sealed class KpiSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) the figure belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the indicator key.</summary>
    public string KpiKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the day of the snapshot.</summary>
    public DateOnly SnapshotDate { get; set; }

    /// <summary>Gets or sets the first day of the period described.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the period described.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets the value as sent by the API; <see langword="null"/> when there was nothing to report.</summary>
    public string? Value { get; set; }

    /// <summary>Gets or sets the details of the indicator as JSON.</summary>
    public string? DetailsJson { get; set; }

    /// <summary>Gets or sets when the value was calculated (UTC).</summary>
    public DateTime ComputedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
