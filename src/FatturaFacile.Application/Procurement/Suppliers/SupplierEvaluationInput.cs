// <copyright file="SupplierEvaluationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The body of a formal supplier evaluation as the client sent it (Laravel "StoreSupplierEvaluationRequest").
/// </summary>
public sealed record SupplierEvaluationInput
{
    /// <summary>
    /// Gets the first day of the evaluated period.
    /// </summary>
    public Optional<string?> EvaluationPeriodStart { get; init; }

    /// <summary>
    /// Gets the last day of the evaluated period.
    /// </summary>
    public Optional<string?> EvaluationPeriodEnd { get; init; }

    /// <summary>
    /// Gets the on-time delivery rate from 0 to 100.
    /// </summary>
    public Optional<decimal?> OnTimeDeliveryRate { get; init; }

    /// <summary>
    /// Gets the quality acceptance rate from 0 to 100.
    /// </summary>
    public Optional<decimal?> QualityAcceptanceRate { get; init; }

    /// <summary>
    /// Gets the price competitiveness score from 0 to 100.
    /// </summary>
    public Optional<decimal?> PriceCompetitivenessScore { get; init; }

    /// <summary>
    /// Gets the overall rating letter.
    /// </summary>
    public Optional<string?> OverallRating { get; init; }

    /// <summary>
    /// Gets a value indicating whether the supplier stays on the approved vendor list.
    /// </summary>
    public Optional<bool?> IsApprovedVendor { get; init; }

    /// <summary>
    /// Gets the comments of the evaluator.
    /// </summary>
    public Optional<string?> Comments { get; init; }
}
