// <copyright file="AbcEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// An item to rank in the Pareto classification.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Value">The consumption value of the item.</param>
public sealed record AbcEntry(Guid Id, decimal Value);
