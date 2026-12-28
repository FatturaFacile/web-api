// <copyright file="PivotMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>The description of a pivot.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="Truncated">Whether the row limit cut a level.</param>
/// <param name="Layout">The layout.</param>
public sealed record PivotMetaDto(string Dataset, bool Truncated, PivotLayout Layout);
