// <copyright file="GetGoodsReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Gets a goods receipt with its lines ("GET /api/v1/purchases/goods-receipts/{id}").
/// </summary>
/// <param name="Id">The receipt identifier.</param>
public sealed record GetGoodsReceiptQuery(Guid Id) : IQuery<GoodsReceiptDto>;
