// <copyright file="SrmComponents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The component scores of a supplier rating before they are written as texts.
/// </summary>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score.</param>
/// <param name="InvoiceAccuracyRate">The invoice accuracy rate.</param>
/// <param name="RfqResponsivenessRate">The RFQ responsiveness rate.</param>
public sealed record SrmComponents(
    decimal? OnTimeDeliveryRate,
    decimal? QualityAcceptanceRate,
    decimal? PriceCompetitivenessScore,
    decimal? InvoiceAccuracyRate,
    decimal? RfqResponsivenessRate);
