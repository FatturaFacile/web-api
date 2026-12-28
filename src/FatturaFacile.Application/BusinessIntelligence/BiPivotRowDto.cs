// <copyright file="BiPivotRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A row of a pivot table.</summary>
/// <param name="Members">The members of the row dimensions.</param>
/// <param name="Cells">The figures by column index.</param>
/// <param name="Totals">The figures of the whole row.</param>
public sealed record BiPivotRowDto(
    IReadOnlyList<string?> Members,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, object?>> Cells,
    IReadOnlyDictionary<string, object?> Totals);
