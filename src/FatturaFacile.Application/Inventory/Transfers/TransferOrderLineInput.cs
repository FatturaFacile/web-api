// <copyright file="TransferOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// One line of a new transfer order.
/// </summary>
/// <param name="StockItemId">The item (required, one of the tenant).</param>
/// <param name="LotId">The lot to move (one of the tenant); any lot of the item, in the order of its picking strategy, when missing.</param>
/// <param name="Quantity">The quantity (required, greater than 0).</param>
public sealed record TransferOrderLineInput(Optional<Guid?> StockItemId, Optional<Guid?> LotId, Optional<decimal?> Quantity);
