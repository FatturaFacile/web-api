// <copyright file="PivotCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A cell of a pivot.</summary>
/// <param name="Values">The values by key.</param>
/// <param name="Styles">The formatting by key.</param>
public sealed record PivotCellDto(IReadOnlyDictionary<string, object?> Values, IReadOnlyDictionary<string, PivotStyleDto> Styles);
