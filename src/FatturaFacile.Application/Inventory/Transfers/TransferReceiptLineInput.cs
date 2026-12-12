// <copyright file="TransferReceiptLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// What arrived of one line of a transfer order.
/// </summary>
/// <param name="LineId">The line (required, one of the order, at most once per receipt).</param>
/// <param name="Quantity">The units that arrived in good condition (required, greater than 0).</param>
/// <param name="DamagedQuantity">The units that arrived damaged (not negative); they stay on the transit bin for a manager.</param>
/// <param name="DiscrepancyReason">Why units are damaged or missing (at most 500 characters).</param>
/// <param name="DestinationBinId">The bin of the destination warehouse the good units go to; the default bin when missing.</param>
public sealed record TransferReceiptLineInput(
    Optional<Guid?> LineId,
    Optional<decimal?> Quantity,
    Optional<decimal?> DamagedQuantity,
    Optional<string?> DiscrepancyReason,
    Optional<Guid?> DestinationBinId);
