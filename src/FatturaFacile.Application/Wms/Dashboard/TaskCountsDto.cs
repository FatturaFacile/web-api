// <copyright file="TaskCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A count of WMS tasks per task type.
/// </summary>
/// <param name="Putaway">The put away tasks.</param>
/// <param name="Pick">The pick tasks.</param>
/// <param name="Replenish">The replenishment tasks.</param>
/// <param name="Count">The count tasks.</param>
/// <param name="Move">The move tasks.</param>
public sealed record TaskCountsDto(int Putaway, int Pick, int Replenish, int Count, int Move)
{
    /// <summary>Gets the counts of a period without tasks.</summary>
    public static TaskCountsDto Empty { get; } = new(Putaway: 0, Pick: 0, Replenish: 0, Count: 0, Move: 0);
}
