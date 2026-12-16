// <copyright file="RollupResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>The outcome of a rollup.</summary>
/// <param name="Items">The rolled items.</param>
/// <param name="Roots">The root items of the trees.</param>
public sealed record RollupResult(
    IReadOnlyDictionary<Guid, RolledItem> Items,
    IReadOnlyList<Guid> Roots);
