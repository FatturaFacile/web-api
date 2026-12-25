// <copyright file="WidgetLayoutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The rectangle of a widget on the grid.</summary>
/// <param name="X">The first column.</param>
/// <param name="Y">The first row.</param>
/// <param name="W">The width in columns.</param>
/// <param name="H">The height in rows.</param>
public sealed record WidgetLayoutDto(int X, int Y, int W, int H);
