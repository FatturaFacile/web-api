// <copyright file="SrmComponentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The component scores of a supplier rating, as two-decimal texts or <see langword="null"/> without data.
/// </summary>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate, lowered by the non-conformance penalty.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score.</param>
/// <param name="InvoiceAccuracyRate">The share of the matched invoices that were not blocked.</param>
/// <param name="RfqResponsivenessRate">The share of the RFQ invitations that were answered.</param>
public sealed record SrmComponentsDto(
    string? OnTimeDeliveryRate,
    string? QualityAcceptanceRate,
    string? PriceCompetitivenessScore,
    string? InvoiceAccuracyRate,
    string? RfqResponsivenessRate);
