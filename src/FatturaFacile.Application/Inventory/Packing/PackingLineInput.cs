// <copyright file="PackingLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// One line of a packing calculation request.
/// </summary>
/// <param name="StockItemId">The stock item (required).</param>
/// <param name="Quantity">The quantity to pack (required, greater than zero).</param>
public sealed record PackingLineInput(Optional<Guid?> StockItemId, Optional<decimal?> Quantity);
