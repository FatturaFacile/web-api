// <copyright file="ReceiveProcurementGoodsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Receives goods against a purchase order.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Input">The receipt.</param>
public sealed record ReceiveProcurementGoodsCommand(Guid Id, ReceiptInput Input) : ICommand<PurchaseReceiptDto>, ITransactionalRequest;
