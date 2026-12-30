// <copyright file="PivotColumnHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A column of a pivot.</summary>
/// <param name="Index">The position.</param>
/// <param name="Tuple">The values of the column groupings.</param>
/// <param name="Label">The label.</param>
public sealed record PivotColumnHeaderDto(int Index, IReadOnlyList<string?> Tuple, string Label);
