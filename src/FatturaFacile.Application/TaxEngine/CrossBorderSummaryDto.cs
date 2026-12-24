// <copyright file="CrossBorderSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Cross-border revenue by destination country with the threshold progress.</summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="Countries">By country.</param>
/// <param name="Totals">Totals.</param>
/// <param name="Thresholds">Thresholds.</param>
/// <param name="Settings">Settings.</param>
public sealed record CrossBorderSummaryDto(
    int Year,
    int? Quarter,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    IReadOnlyList<TaxCountrySalesDto> Countries,
    TaxSalesTotalsDto Totals,
    TaxGaugesDto Thresholds,
    TaxSettingsSummaryDto Settings);
