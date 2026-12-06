// <copyright file="ReceiveGoodsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Receives goods against a purchase order ("POST /api/v1/purchases/orders/{id}/receive"): the goods receipt is numbered on
/// the gapless "goods_receipt" series and the received quantities of the order lines grow.
/// </summary>
/// <param name="OrderId">The purchase order.</param>
/// <param name="Lines">The quantity received for each order line (order line identifier to quantity); every open quantity
/// is received when it is missing or empty.</param>
/// <param name="Date">The receipt date; today on the company calendar when missing.</param>
/// <param name="Notes">The notes.</param>
public sealed record ReceiveGoodsCommand(Guid OrderId, IReadOnlyDictionary<string, decimal>? Lines, DateOnly? Date, string? Notes) : ICommand<GoodsReceiptDto>, ITransactionalRequest;
