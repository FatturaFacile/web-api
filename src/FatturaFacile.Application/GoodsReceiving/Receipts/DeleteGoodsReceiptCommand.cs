// <copyright file="DeleteGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Deletes a draft goods receipt with its lines (Laravel "GoodsReceiptService::destroy").
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record DeleteGoodsReceiptCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
