// <copyright file="SrmWeightsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The weight of each component in the composite score of a supplier rating.
/// </summary>
/// <param name="OnTimeDeliveryRate">The weight of the on-time delivery rate.</param>
/// <param name="QualityAcceptanceRate">The weight of the quality acceptance rate.</param>
/// <param name="PriceCompetitivenessScore">The weight of the price competitiveness score.</param>
/// <param name="InvoiceAccuracyRate">The weight of the invoice accuracy rate.</param>
/// <param name="RfqResponsivenessRate">The weight of the RFQ responsiveness rate.</param>
public sealed record SrmWeightsDto(
    int OnTimeDeliveryRate,
    int QualityAcceptanceRate,
    int PriceCompetitivenessScore,
    int InvoiceAccuracyRate,
    int RfqResponsivenessRate);
