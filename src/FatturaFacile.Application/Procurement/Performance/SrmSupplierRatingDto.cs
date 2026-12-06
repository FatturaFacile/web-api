// <copyright file="SrmSupplierRatingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The SRM rating of a supplier: the weighted composite of its delivery, quality, price, invoice and RFQ figures.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The company name of the supplier.</param>
/// <param name="QualificationStatus">The qualification status of the supplier.</param>
/// <param name="Period">The rated period.</param>
/// <param name="Components">The component scores.</param>
/// <param name="Weights">The weights of the components.</param>
/// <param name="Score">The composite score with two decimals, or <see langword="null"/> without data.</param>
/// <param name="Tier">The tier letter of the score (A, B, C or D).</param>
/// <param name="Sample">The size of the data the rating was computed from.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SrmSupplierRatingDto(
    Guid SupplierId,
    string SupplierName,
    string QualificationStatus,
    SrmPeriodDto Period,
    SrmComponentsDto Components,
    SrmWeightsDto Weights,
    string? Score,
    string? Tier,
    SrmSampleDto Sample);
