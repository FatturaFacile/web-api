// <copyright file="MarginDrillStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>One step of a drill-down: the value picked on a dimension.</summary>
/// <param name="Dimension">The dimension.</param>
/// <param name="Value">The key picked.</param>
public sealed record MarginDrillStep(string? Dimension, string? Value);
