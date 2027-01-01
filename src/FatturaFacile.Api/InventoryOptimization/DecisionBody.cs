// <copyright file="DecisionBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>The answer to an invitation.</summary>
/// <param name="Decision">Accept, decline or withdraw.</param>
public sealed record DecisionBody(string? Decision);
