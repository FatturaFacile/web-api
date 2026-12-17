// <copyright file="ManufacturingCalendarDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The gross hours of one day of a work center, replacing its weekly calendar.</summary>
public sealed class ManufacturingCalendarDay : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly CalendarDate { get; set; }

    /// <summary>Gets or sets the gross hours, zero for a closure.</summary>
    public decimal AvailableHours { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
