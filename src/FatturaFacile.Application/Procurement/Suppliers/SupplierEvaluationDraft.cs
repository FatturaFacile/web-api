// <copyright file="SupplierEvaluationDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The figures of an evaluation that is about to be recorded, typed and validated.
/// </summary>
/// <param name="Period">The evaluated period.</param>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate from 0 to 100.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate from 0 to 100.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score from 0 to 100.</param>
/// <param name="OverallRating">The overall rating letter.</param>
/// <param name="IsApprovedVendor">Whether the supplier stays on the approved vendor list.</param>
/// <param name="Comments">The comments, or <see langword="null"/>.</param>
public sealed record SupplierEvaluationDraft(
    ProcurementPeriod Period,
    decimal OnTimeDeliveryRate,
    decimal QualityAcceptanceRate,
    decimal PriceCompetitivenessScore,
    string OverallRating,
    bool IsApprovedVendor,
    string? Comments);
