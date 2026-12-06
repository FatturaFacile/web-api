// <copyright file="SupplierEvaluationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The columns of the evaluation list that the grid protocol can sort, filter and enumerate. The rates are compared as doubles
/// because SQLite cannot order or compare decimals.
/// </summary>
public static class SupplierEvaluationListing
{
    /// <summary>
    /// Gets the grid columns of the evaluation list.
    /// </summary>
    public static GridColumnMap<SupplierEvaluation> Columns { get; } = new GridColumnMap<SupplierEvaluation>()
        .Add("id", e => e.Id)
        .Add("supplier_id", e => e.SupplierId)
        .Add("evaluator_user_id", e => e.EvaluatorUserId)
        .Add("evaluation_period_start", e => e.EvaluationPeriodStart)
        .Add("evaluation_period_end", e => e.EvaluationPeriodEnd)
        .Add("on_time_delivery_rate", e => (double)e.OnTimeDeliveryRate)
        .Add("quality_acceptance_rate", e => (double)e.QualityAcceptanceRate)
        .Add("price_competitiveness_score", e => (double)e.PriceCompetitivenessScore)
        .Add("overall_rating", e => e.OverallRating)
        .Add("is_approved_vendor", e => e.IsApprovedVendor)
        .Add("created_at", e => e.CreatedAt);
}
