// <copyright file="GetGoodsReceiptVoucherPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Gets the internal goods receipt voucher of a posted receipt as a PDF, in the language of the request.
/// </summary>
/// <param name="Id">The receipt.</param>
public sealed record GetGoodsReceiptVoucherPdfQuery(Guid Id) : IQuery<GoodsReceiptVoucherFile>;
