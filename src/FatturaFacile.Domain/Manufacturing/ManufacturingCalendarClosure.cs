// <copyright file="ManufacturingCalendarClosure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A planned shutdown of a working calendar.</summary>
public sealed class ManufacturingCalendarClosure : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the calendar.</summary>
    public Guid CalendarId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
