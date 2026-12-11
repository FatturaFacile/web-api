// <copyright file="GoodsReceiptVoucherFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// The PDF of an internal goods receipt voucher.
/// </summary>
/// <param name="Content">The bytes of the PDF file.</param>
/// <param name="FileName">The name the file is offered under.</param>
public sealed record GoodsReceiptVoucherFile(ReadOnlyMemory<byte> Content, string FileName);
