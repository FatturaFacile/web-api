// <copyright file="WidgetLayoutInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The sent part of the rectangle of a widget.</summary>
/// <param name="X">The first column.</param>
/// <param name="Y">The first row.</param>
/// <param name="W">The width.</param>
/// <param name="H">The height.</param>
public sealed record WidgetLayoutInput(int? X, int? Y, int? W, int? H);
