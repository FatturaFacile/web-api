// <copyright file="DeliveryQuantities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The quantities of one delivery of an order line.
/// </summary>
/// <param name="Ordered">The ordered quantity (ordered minus cancelled).</param>
/// <param name="PreviouslyReceived">The quantity received by the earlier receipts.</param>
/// <param name="Received">The quantity received now.</param>
/// <param name="Rejected">The quantity rejected now.</param>
public sealed record DeliveryQuantities(decimal Ordered, decimal PreviouslyReceived, decimal Received, decimal Rejected);
