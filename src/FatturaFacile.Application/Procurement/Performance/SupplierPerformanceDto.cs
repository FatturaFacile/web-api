// <copyright file="SupplierPerformanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The performance figures of a supplier as the API returns them: two-decimal texts, or <see langword="null"/> without data.
/// </summary>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate in percent.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate in percent.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score.</param>
/// <param name="OverallScore">The average of the available figures.</param>
/// <param name="OverallRating">The rating letter of the overall score.</param>
/// <param name="ReceiptLines">The number of receipt lines read.</param>
/// <param name="OrderLines">The number of order lines with a list price read.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SupplierPerformanceDto(
    string? OnTimeDeliveryRate,
    string? QualityAcceptanceRate,
    string? PriceCompetitivenessScore,
    string? OverallScore,
    string? OverallRating,
    int ReceiptLines,
    int OrderLines)
{
    /// <summary>
    /// Maps the figures to the response contract.
    /// </summary>
    /// <param name="metrics">The figures.</param>
    /// <returns>The response record.</returns>
    public static SupplierPerformanceDto From(SupplierMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        return new SupplierPerformanceDto(
            ProcurementDecimal.Text(metrics.OnTimeDeliveryRate),
            ProcurementDecimal.Text(metrics.QualityAcceptanceRate),
            ProcurementDecimal.Text(metrics.PriceCompetitivenessScore),
            ProcurementDecimal.Text(metrics.OverallScore),
            metrics.OverallRating,
            metrics.ReceiptLines,
            metrics.OrderLines);
    }
}
