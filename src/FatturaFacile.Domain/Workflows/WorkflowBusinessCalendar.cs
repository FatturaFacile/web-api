// <copyright file="WorkflowBusinessCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>The working week of a company, on which time limits, reminders and escalations are counted.</summary>
public sealed class WorkflowBusinessCalendar : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The time zone used when none is given.</summary>
    public const string DefaultTimezone = "Europe/Rome";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the IANA time zone of the working hours.</summary>
    public string Timezone { get; set; } = DefaultTimezone;

    /// <summary>Gets or sets a value indicating whether Monday is worked.</summary>
    public bool WorkMonday { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Tuesday is worked.</summary>
    public bool WorkTuesday { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Wednesday is worked.</summary>
    public bool WorkWednesday { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Thursday is worked.</summary>
    public bool WorkThursday { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Friday is worked.</summary>
    public bool WorkFriday { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Saturday is worked.</summary>
    public bool WorkSaturday { get; set; }

    /// <summary>Gets or sets a value indicating whether Sunday is worked.</summary>
    public bool WorkSunday { get; set; }

    /// <summary>Gets or sets the start of the working day, in local time.</summary>
    public TimeOnly WorkHoursStart { get; set; } = new(8, 30);

    /// <summary>Gets or sets the end of the working day, in local time.</summary>
    public TimeOnly WorkHoursEnd { get; set; } = new(17, 30);

    /// <summary>Gets or sets a value indicating whether nodes without their own calendar use this one.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Tells whether a day of the week is worked.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The result.</returns>
    public bool Works(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => WorkMonday,
        DayOfWeek.Tuesday => WorkTuesday,
        DayOfWeek.Wednesday => WorkWednesday,
        DayOfWeek.Thursday => WorkThursday,
        DayOfWeek.Friday => WorkFriday,
        DayOfWeek.Saturday => WorkSaturday,
        DayOfWeek.Sunday => WorkSunday,
        _ => false,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
