// <copyright file="RpLocalHoliday.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>A local holiday (patron saint and the like). A row without a tenant is a generic default every tenant reads.</summary>
public sealed class RpLocalHoliday : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the two letter country code.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the canton or province; null for the whole country.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the municipality; null for the whole region.</summary>
    public string? Municipality { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the day of the month.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets the year; null when the holiday repeats every year.</summary>
    public int? Year { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the fraction of the day off (1 is the whole day).</summary>
    public decimal DayFraction { get; set; } = 1m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
