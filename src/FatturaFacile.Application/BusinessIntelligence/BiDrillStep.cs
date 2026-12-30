// <copyright file="BiDrillStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>One step of a drill-down: the member chosen on a dimension.</summary>
/// <param name="Dimension">The dimension.</param>
/// <param name="Value">The member; none is the empty member.</param>
public sealed record BiDrillStep(string? Dimension, string? Value);
