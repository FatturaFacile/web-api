// <copyright file="ThroughputDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The tasks completed in one day.
/// </summary>
/// <param name="Date">The day ("yyyy-MM-dd").</param>
/// <param name="Total">The tasks completed.</param>
/// <param name="Putaway">The put away tasks.</param>
/// <param name="Pick">The pick tasks.</param>
/// <param name="Replenish">The replenishment tasks.</param>
/// <param name="Count">The count tasks.</param>
/// <param name="Move">The move tasks.</param>
public sealed record ThroughputDayDto(string Date, int Total, int Putaway, int Pick, int Replenish, int Count, int Move)
{
    /// <summary>Creates a day without completed tasks.</summary>
    /// <param name="date">The day ("yyyy-MM-dd").</param>
    /// <returns>The day.</returns>
    public static ThroughputDayDto Quiet(string date) => new(date, Total: 0, Putaway: 0, Pick: 0, Replenish: 0, Count: 0, Move: 0);
}
