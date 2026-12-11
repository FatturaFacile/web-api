// <copyright file="GoodsReceiptAbilitiesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// What the caller may do with a receipt (Laravel "GoodsReceiptPolicy").
/// </summary>
/// <param name="Update">Whether the draft can be changed.</param>
/// <param name="Delete">Whether the draft can be deleted.</param>
/// <param name="Post">Whether the draft can be posted.</param>
/// <param name="ApproveTolerance">Whether the caller can authorise the held delivery.</param>
/// <param name="RejectTolerance">Whether the caller can refuse the held delivery.</param>
/// <param name="ResolveQuality">Whether the quarantine can be resolved.</param>
/// <param name="RaiseNcr">Whether a non-conformity report can be raised.</param>
/// <param name="Cancel">Whether the receipt can be cancelled.</param>
/// <param name="DownloadVoucher">Whether the internal voucher can be downloaded.</param>
public sealed record GoodsReceiptAbilitiesDto(
    bool Update,
    bool Delete,
    bool Post,
    bool ApproveTolerance,
    bool RejectTolerance,
    bool ResolveQuality,
    bool RaiseNcr,
    bool Cancel,
    bool DownloadVoucher);
