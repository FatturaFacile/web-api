// <copyright file="PassiveInvoiceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// A line of a received document as exposed by the API (every stored column except "deleted_at", with decimals as fixed-scale
/// strings).
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="PassiveInvoiceId">The owning document.</param>
/// <param name="LineNumber">The line number inside the document.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="LineTotal">The taxable total of the line.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="VatNature">The VAT nature code.</param>
/// <param name="CostAccountId">The cost account.</param>
/// <param name="CostAccountSource">Where the cost account comes from.</param>
/// <param name="IsCapitalAsset">Whether the line is a capital asset.</param>
/// <param name="AssetCategoryId">The asset category.</param>
/// <param name="CompetenceStartDate">The start of the economic competence period.</param>
/// <param name="CompetenceEndDate">The end of the economic competence period.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PassiveInvoiceLineDto(
    Guid Id,
    Guid? TenantId,
    Guid PassiveInvoiceId,
    int LineNumber,
    string Description,
    [property: FixedScaleDecimal(4)] decimal? Quantity,
    string? UnitOfMeasure,
    [property: FixedScaleDecimal(8)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    string? VatNature,
    Guid? CostAccountId,
    string? CostAccountSource,
    bool IsCapitalAsset,
    Guid? AssetCategoryId,
    DateOnly? CompetenceStartDate,
    DateOnly? CompetenceEndDate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
