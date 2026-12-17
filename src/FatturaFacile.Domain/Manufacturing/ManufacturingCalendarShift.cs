// <copyright file="ManufacturingCalendarShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A weekly shift of a working calendar.</summary>
public sealed class ManufacturingCalendarShift : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the calendar.</summary>
    public Guid CalendarId { get; set; }

    /// <summary>Gets or sets the ISO day of the week, 1 (Monday) to 7.</summary>
    public int DayOfWeek { get; set; }

    /// <summary>Gets or sets the shift code.</summary>
    public string ShiftCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the local start time.</summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>Gets or sets the local end time; not after the start when the shift crosses midnight.</summary>
    public TimeOnly EndTime { get; set; }

    /// <summary>Gets or sets the minutes of break.</summary>
    public int BreakMinutes { get; set; }

    /// <summary>Gets or sets the labor cost multiplier.</summary>
    public decimal LaborMultiplier { get; set; } = 1m;

    /// <summary>Gets a value indicating whether the shift ends on the following day.</summary>
    public bool CrossesMidnight => EndTime <= StartTime;

    /// <summary>Gets the clock span minus the breaks, never negative.</summary>
    public int NetAvailableMinutes
    {
        get
        {
            var span = (int)(EndTime.ToTimeSpan() - StartTime.ToTimeSpan()).TotalMinutes;
            return Math.Max(0, (span > 0 ? span : span + 1440) - BreakMinutes);
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
