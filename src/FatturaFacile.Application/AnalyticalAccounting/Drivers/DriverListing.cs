// <copyright file="DriverListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The columns of the list of allocation drivers the grid can sort, filter and group by.</summary>
public static class DriverListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<AllocationDriver> Columns { get; } = new GridColumnMap<AllocationDriver>()
        .Add("id", d => d.Id)
        .Add("code", d => d.Code)
        .Add("name", d => d.Name)
        .Add("driver_type", d => d.DriverType)
        .Add("unit", d => d.Unit)
        .Add("is_system", d => d.IsSystem)
        .Add("is_active", d => d.IsActive);
}
