// <copyright file="UpdateGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Replaces the header and the lines of a draft goods receipt (Laravel "GoodsReceiptService::update"); the buyer decision on the
/// tolerance is cleared because it covered the quantities he saw.
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="Body">The new header and lines, already validated.</param>
public sealed record UpdateGoodsReceiptCommand(Guid Id, CreateGoodsReceiptCommand Body) : ICommand<GoodsReceiptDto>, ITransactionalRequest;
