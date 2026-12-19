// <copyright file="RosterViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Builds the views of roster periods and shift templates.</summary>
public static class RosterViews
{
    private const string TimeFormat = "HH:mm";

    /// <summary>Builds the view of a roster period.</summary>
    /// <param name="period">The period.</param>
    /// <returns>The view.</returns>
    public static RosterPeriodDto PeriodOf(RosterSchedulePeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return new RosterPeriodDto
        {
            Id = period.Id,
            LocationOrDepartmentId = period.LocationOrDepartmentId,
            ProductionLineId = period.ProductionLineId,
            PeriodType = period.PeriodType,
            Jurisdiction = period.Jurisdiction,
            StartDate = period.StartDate,
            EndDate = period.EndDate,
            Status = period.Status,
            PublishedAt = period.PublishedAt is { } published ? DateTime.SpecifyKind(published, DateTimeKind.Utc) : null,
            LockedAt = period.LockedAt is { } locked ? DateTime.SpecifyKind(locked, DateTimeKind.Utc) : null,
        };
    }

    /// <summary>Builds the view of a shift template.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The view.</returns>
    public static RosterTemplateDto TemplateOf(RosterShiftTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new RosterTemplateDto
        {
            Id = template.Id,
            Code = template.Code,
            Name = RosterJson.ReadNames(template.NameJson),
            StartTime = template.StartTime.ToString(TimeFormat, CultureInfo.InvariantCulture),
            EndTime = template.EndTime.ToString(TimeFormat, CultureInfo.InvariantCulture),
            BreakMinutes = template.BreakMinutes,
            ColorHex = template.ColorHex,
            NightSurchargeApplicable = template.NightSurchargeApplicable,
            IsOnCall = template.IsOnCall,
            IsActive = template.IsActive,
        };
    }
}
