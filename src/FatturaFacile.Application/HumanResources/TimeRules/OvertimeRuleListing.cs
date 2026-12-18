// <copyright file="OvertimeRuleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The columns of the lists of the time rules a grid can sort and filter by.</summary>
public static class OvertimeRuleListing
{
    /// <summary>Gets the columns of the overtime rules.</summary>
    public static GridColumnMap<OvertimeRule> Rules { get; } = new GridColumnMap<OvertimeRule>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("basis", x => x.Basis)
        .Add("threshold_minutes", x => x.ThresholdMinutes)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the columns of the monthly closings.</summary>
    public static GridColumnMap<TimePeriodClosing> Closings { get; } = new GridColumnMap<TimePeriodClosing>()
        .Add("id", x => x.Id)
        .Add("year", x => x.Year)
        .Add("month", x => x.Month)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of the schedule groups.</summary>
    public static GridColumnMap<ScheduleGroup> Groups { get; } = new GridColumnMap<ScheduleGroup>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("is_active", x => x.IsActive);
}
