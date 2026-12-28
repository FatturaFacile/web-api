// <copyright file="WidgetPlacement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The new rectangle of one widget in a saved layout.</summary>
/// <param name="Id">The widget.</param>
/// <param name="X">The first column.</param>
/// <param name="Y">The first row.</param>
/// <param name="W">The width in columns.</param>
/// <param name="H">The height in rows.</param>
public sealed record WidgetPlacement(Guid? Id, int? X, int? Y, int? W, int? H);
