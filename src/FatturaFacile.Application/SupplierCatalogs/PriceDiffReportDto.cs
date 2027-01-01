// <copyright file="PriceDiffReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A price change report.</summary>
/// <param name="Id">The id.</param>
/// <param name="ImportId">The import id.</param>
/// <param name="ImportFileName">The import file name.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="ThresholdPercent">The threshold percent.</param>
/// <param name="ItemsCompared">The items compared.</param>
/// <param name="ItemsChanged">The items changed.</param>
/// <param name="ItemsAboveThreshold">The items above threshold.</param>
/// <param name="ItemsNew">The items new.</param>
/// <param name="PromotedImpacted">The promoted impacted.</param>
/// <param name="Status">The status.</param>
/// <param name="GeneratedAt">The generated at.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record PriceDiffReportDto(
    Guid Id,
    Guid ImportId,
    string? ImportFileName,
    Guid SupplierId,
    string? SupplierName,
    decimal ThresholdPercent,
    int ItemsCompared,
    int ItemsChanged,
    int ItemsAboveThreshold,
    int ItemsNew,
    int PromotedImpacted,
    string Status,
    DateTime? GeneratedAt,
    DateTime? CreatedAt);
