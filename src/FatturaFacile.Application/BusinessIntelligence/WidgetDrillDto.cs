// <copyright file="WidgetDrillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Where a widget is on its drill path.</summary>
/// <param name="Path">The dimensions of the path.</param>
/// <param name="Level">The number of steps taken.</param>
/// <param name="CurrentDimension">The dimension shown.</param>
/// <param name="NextDimension">The dimension a click leads to; none at the last level.</param>
public sealed record WidgetDrillDto(IReadOnlyList<string> Path, int Level, string? CurrentDimension, string? NextDimension);
