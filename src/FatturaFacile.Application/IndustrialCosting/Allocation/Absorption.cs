// <copyright file="Absorption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>The fixed overhead taken up by the production.</summary>
/// <param name="Absorbed">The absorbed part.</param>
/// <param name="SubActivity">The part left by the idle capacity.</param>
public sealed record Absorption(decimal Absorbed, decimal SubActivity);
