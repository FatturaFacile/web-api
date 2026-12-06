// <copyright file="SupplierMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The delivery, quality and price figures of a supplier over a period. A figure is <see langword="null"/> when there is no
/// data to compute it from.
/// </summary>
/// <param name="OnTimeDeliveryRate">The share of the received lines that arrived by their due date, in percent.</param>
/// <param name="QualityAcceptanceRate">The share of the received quantity that was kept, in percent.</param>
/// <param name="PriceCompetitivenessScore">The list price over the order price, in percent (at most 100).</param>
/// <param name="OverallScore">The average of the available figures.</param>
/// <param name="OverallRating">The rating letter of the overall score.</param>
/// <param name="ReceiptLines">The number of receipt lines read.</param>
/// <param name="OrderLines">The number of order lines with a list price read.</param>
public sealed record SupplierMetrics(
    decimal? OnTimeDeliveryRate,
    decimal? QualityAcceptanceRate,
    decimal? PriceCompetitivenessScore,
    decimal? OverallScore,
    string? OverallRating,
    int ReceiptLines,
    int OrderLines);
