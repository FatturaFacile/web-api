// <copyright file="InventoryCountRecountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The outcome of a recount request.
/// </summary>
/// <param name="RecountLines">The number of lines sent back for a recount.</param>
public sealed record InventoryCountRecountDto(int RecountLines);
