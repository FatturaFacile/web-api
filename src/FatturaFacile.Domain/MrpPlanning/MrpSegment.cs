// <copyright file="MrpSegment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The minutes of a block on one day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Minutes">The minutes.</param>
public sealed record MrpSegment(DateOnly Date, int Minutes);
