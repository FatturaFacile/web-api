// <copyright file="CancelGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Cancels a draft or held goods receipt (Laravel "GoodsReceiptService::cancel").
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record CancelGoodsReceiptCommand(Guid Id) : ICommand<GoodsReceiptDto>;
