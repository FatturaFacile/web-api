// <copyright file="PostGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Checks the delivery tolerances and posts the goods of a draft receipt to stock, in quarantine when they need an incoming
/// inspection; a delivery out of tolerance is held for a buyer instead (Laravel "GoodsReceiptPostingService::post").
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record PostGoodsReceiptCommand(Guid Id) : ICommand<GoodsReceiptDto>, ITransactionalRequest;
