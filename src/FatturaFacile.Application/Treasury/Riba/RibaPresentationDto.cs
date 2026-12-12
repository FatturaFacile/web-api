// <copyright file="RibaPresentationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.PaymentBatches;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A Ri.Ba. batch as the API shows it (Laravel "RibaPresentation"): the presentation with its receipts. The flat file itself is not part of
/// it, it is downloaded.
/// </summary>
/// <param name="Id">The presentation.</param>
/// <param name="PaymentBatchId">The payment batch.</param>
/// <param name="SiaCode">The SIA code of the creditor.</param>
/// <param name="FileName">The name of the file, once exported.</param>
/// <param name="FileSha256">The SHA-256 of the file, once exported.</param>
/// <param name="ExportedAt">When the file was exported.</param>
/// <param name="CreatedAt">When the batch was created.</param>
/// <param name="UpdatedAt">When the batch was last changed.</param>
/// <param name="Receipts">The receipts.</param>
/// <param name="PaymentBatch">The payment batch, without its payment lines (shown with the batch only).</param>
public sealed record RibaPresentationDto(
    Guid Id,
    Guid PaymentBatchId,
    string SiaCode,
    string? FileName,
    string? FileSha256,
    DateTime? ExportedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<RibaReceiptDto> Receipts,
    PaymentBatchDto? PaymentBatch);
