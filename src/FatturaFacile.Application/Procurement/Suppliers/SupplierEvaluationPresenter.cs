// <copyright file="SupplierEvaluationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Maps a supplier evaluation to the response contracts.
/// </summary>
public static class SupplierEvaluationPresenter
{
    /// <summary>
    /// Maps an evaluation to the contract of the formal evaluation endpoint.
    /// </summary>
    /// <param name="evaluation">The evaluation.</param>
    /// <returns>The response record.</returns>
    public static SupplierEvaluationDto Map(SupplierEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        return new SupplierEvaluationDto(
            evaluation.Id,
            evaluation.SupplierId,
            evaluation.EvaluationPeriodStart,
            evaluation.EvaluationPeriodEnd,
            ProcurementDecimal.Text(evaluation.OnTimeDeliveryRate),
            ProcurementDecimal.Text(evaluation.QualityAcceptanceRate),
            ProcurementDecimal.Text(evaluation.PriceCompetitivenessScore),
            evaluation.OverallRating,
            evaluation.IsApprovedVendor,
            evaluation.EvaluatorUserId,
            evaluation.Comments,
            evaluation.CreatedAt);
    }

    /// <summary>
    /// Maps an evaluation to the contract of the computed evaluation endpoint.
    /// </summary>
    /// <param name="evaluation">The evaluation.</param>
    /// <param name="period">The period of the request.</param>
    /// <returns>The response record.</returns>
    public static ComputedEvaluationDto MapComputed(SupplierEvaluation evaluation, ProcurementPeriod period)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        ArgumentNullException.ThrowIfNull(period);
        return new ComputedEvaluationDto(
            evaluation.Id,
            evaluation.SupplierId,
            period.FromText(),
            period.ToText(),
            ProcurementDecimal.Text(evaluation.OnTimeDeliveryRate),
            ProcurementDecimal.Text(evaluation.QualityAcceptanceRate),
            ProcurementDecimal.Text(evaluation.PriceCompetitivenessScore),
            evaluation.OverallRating);
    }
}
