// <copyright file="SupplierEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// A recorded supplier evaluation (the Laravel model as the evaluation endpoint returns it).
/// </summary>
/// <param name="Id">The evaluation.</param>
/// <param name="SupplierId">The evaluated supplier.</param>
/// <param name="EvaluationPeriodStart">The first day of the period.</param>
/// <param name="EvaluationPeriodEnd">The last day of the period.</param>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate, with two decimals.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate, with two decimals.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score, with two decimals.</param>
/// <param name="OverallRating">The overall rating letter.</param>
/// <param name="IsApprovedVendor">Whether the supplier stays on the approved vendor list.</param>
/// <param name="EvaluatorUserId">The user who recorded the evaluation.</param>
/// <param name="Comments">The comments.</param>
/// <param name="CreatedAt">The moment the evaluation was recorded.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel model field by field.")]
public sealed record SupplierEvaluationDto(
    Guid Id,
    Guid SupplierId,
    DateOnly EvaluationPeriodStart,
    DateOnly EvaluationPeriodEnd,
    string OnTimeDeliveryRate,
    string QualityAcceptanceRate,
    string PriceCompetitivenessScore,
    string OverallRating,
    bool IsApprovedVendor,
    Guid EvaluatorUserId,
    string? Comments,
    DateTime? CreatedAt);
