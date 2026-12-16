// <copyright file="DriverValueListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The columns of the list of driver values the grid can sort, filter and group by.</summary>
public static class DriverValueListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<DriverValue> Columns { get; } = new GridColumnMap<DriverValue>()
        .Add("id", v => v.Id)
        .Add("analytical_center_id", v => v.AnalyticalCenterId)
        .Add("period_key", v => v.PeriodKey)
        .Add("value", v => v.Value);
}
