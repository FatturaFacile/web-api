// <copyright file="WorkflowCalendarHoliday.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>A day a business calendar does not work.</summary>
public sealed class WorkflowCalendarHoliday : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the calendar.</summary>
    public Guid CalendarId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly HolidayDate { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind, one of <see cref="WorkflowHolidayTypes"/>.</summary>
    public string HolidayType { get; set; } = WorkflowHolidayTypes.Company;

    /// <summary>Gets or sets the country, canton or city the day belongs to.</summary>
    public string? Region { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
