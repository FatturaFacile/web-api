// <copyright file="OcrReviewedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>A line of a reviewed document.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price of a unit.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="VatRate">The VAT rate, from 0 to 100.</param>
/// <param name="GlAccountId">The ledger account.</param>
/// <param name="VatCodeId">The VAT code.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="PurchaseOrderLineId">The line of the purchase order it is matched with.</param>
/// <param name="RfqLineId">The line of the request for quotation it is matched with.</param>
/// <param name="SourceLineIndex">The position of the line in what the engine read.</param>
public sealed record OcrReviewedLine(
    string? Description,
    decimal? Quantity,
    decimal? UnitPrice,
    decimal? NetAmount,
    decimal? VatRate,
    Guid? GlAccountId,
    Guid? VatCodeId,
    Guid? CostCenterId,
    Guid? PurchaseOrderLineId,
    Guid? RfqLineId,
    int? SourceLineIndex);
