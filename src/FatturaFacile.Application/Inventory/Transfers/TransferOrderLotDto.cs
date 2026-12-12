// <copyright file="TransferOrderLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A lot that left the source warehouse for a line of a transfer order, and how much of it was received.
/// </summary>
/// <param name="LotId">The lot, or <see langword="null"/> for lot-less stock.</param>
/// <param name="QuantityShipped">The quantity that left the source warehouse (four decimals).</param>
/// <param name="QuantityReceived">The quantity received at the destination (four decimals).</param>
public sealed record TransferOrderLotDto(Guid? LotId, string QuantityShipped, string QuantityReceived);
