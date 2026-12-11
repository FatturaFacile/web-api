// <copyright file="GetGoodsReceiptVoucherQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Gets the internal goods receipt voucher of a posted receipt as structured data.
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record GetGoodsReceiptVoucherQuery(Guid Id) : IQuery<GoodsReceiptVoucherDto>;
