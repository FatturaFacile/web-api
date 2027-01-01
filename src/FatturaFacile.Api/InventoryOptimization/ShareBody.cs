// <copyright file="ShareBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>The fixed share of a member.</summary>
/// <param name="SharePct">The percentage.</param>
public sealed record ShareBody(decimal? SharePct);
