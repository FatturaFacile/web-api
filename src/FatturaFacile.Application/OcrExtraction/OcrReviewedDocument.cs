// <copyright file="OcrReviewedDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>A document as a person reviewed it, to be saved as a draft or confirmed.</summary>
/// <param name="Category">The kind of document; empty keeps the one of the job.</param>
/// <param name="VendorId">The supplier.</param>
/// <param name="Header">The header.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Lines">The lines.</param>
/// <param name="PurchaseOrderIds">The purchase orders the document is matched with.</param>
/// <param name="GoodsReceiptIds">The goods receipts the document is matched with.</param>
/// <param name="MatchOverrideReason">Why a mismatch with the orders is accepted.</param>
/// <param name="ExpenseCategoryId">The expense category.</param>
/// <param name="RfqId">The request for quotation.</param>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record OcrReviewedDocument(
    string? Category,
    Guid? VendorId,
    OcrReviewedHeader? Header,
    OcrReviewedTotals? Totals,
    IReadOnlyList<OcrReviewedLine>? Lines,
    IReadOnlyList<Guid?>? PurchaseOrderIds,
    IReadOnlyList<Guid?>? GoodsReceiptIds,
    string? MatchOverrideReason,
    Guid? ExpenseCategoryId,
    Guid? RfqId,
    Guid? WarehouseId);
