// <copyright file="RpLocalHolidayColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the local holidays.</summary>
public static class RpLocalHolidayColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpLocalHoliday> Map { get; } = new GridColumnMap<RpLocalHoliday>()
        .Add("country", x => x.Country)
        .Add("region_code", x => x.RegionCode)
        .Add("municipality", x => x.Municipality)
        .Add("month", x => x.Month)
        .Add("day", x => x.Day)
        .Add("year", x => x.Year)
        .Add("name", x => x.Name);
}
