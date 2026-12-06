// <copyright file="GetGoodsReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Gets a goods receipt with its lines.
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record GetGoodsReceiptQuery(Guid Id) : IQuery<PurchaseReceiptDto>;
