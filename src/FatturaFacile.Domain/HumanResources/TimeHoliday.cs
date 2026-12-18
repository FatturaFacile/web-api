// <copyright file="TimeHoliday.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A public holiday that adds to or corrects the calendar of the canton. A row without tenant is shared by every
/// company, a row without canton is valid in every canton.
/// </summary>
public sealed class TimeHoliday : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the canton, or null for every canton.</summary>
    public string? Canton { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly HolidayDate { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the part of the day that is a holiday (1 or 0.5).</summary>
    public decimal DayFraction { get; set; } = 1m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
