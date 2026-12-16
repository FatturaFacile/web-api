// <copyright file="ScheduleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>The columns of the list of schedules the grid can sort, filter and group by.</summary>
public static class ScheduleListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ApportionmentSchedule> Columns { get; } = new GridColumnMap<ApportionmentSchedule>()
        .Add("id", s => s.Id)
        .Add("name", s => s.Name)
        .Add("description", s => s.Description)
        .Add("is_active", s => s.IsActive);
}
