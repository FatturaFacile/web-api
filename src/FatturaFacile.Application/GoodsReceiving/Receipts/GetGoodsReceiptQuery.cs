// <copyright file="GetGoodsReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Gets a goods receipt with its lines and tracking ("GET /api/v1/goods-receipts/{id}").
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record GetGoodsReceiptQuery(Guid Id) : IQuery<GoodsReceiptDto>;
