// <copyright file="SbcConfigDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// The configuration of the sales bounded context screens: the localized copy, the example values and the option lists.
/// </summary>
/// <param name="UiCopy">The localized interface texts, by key.</param>
/// <param name="Presets">The example values of the forms, by key.</param>
/// <param name="HierarchyRoles">The roles of a dossier in a customer hierarchy.</param>
/// <param name="InsolvencyStatuses">The insolvency risk statuses.</param>
/// <param name="LeadStages">The lead lifecycle stages.</param>
/// <param name="ForecastCategories">The forecast categories.</param>
/// <param name="SignatureStandards">The electronic signature standards.</param>
/// <param name="SubscriptionActions">The subscription lifecycle actions.</param>
/// <param name="CommissionBases">The commission accrual bases.</param>
/// <param name="PaymentProviders">The portal payment providers.</param>
/// <param name="RfmSegments">The RFM segments.</param>
/// <param name="TenderFrameworks">The tender procurement frameworks.</param>
/// <param name="BStockGrades">The B-stock condition grades.</param>
/// <param name="NpsCategories">The NPS respondent categories.</param>
/// <param name="WelfareRegimes">The corporate welfare fiscal regimes.</param>
public sealed record SbcConfigDto(
    IReadOnlyDictionary<string, string> UiCopy,
    IReadOnlyDictionary<string, string> Presets,
    IReadOnlyList<SbcOptionDto> HierarchyRoles,
    IReadOnlyList<SbcOptionDto> InsolvencyStatuses,
    IReadOnlyList<SbcOptionDto> LeadStages,
    IReadOnlyList<SbcOptionDto> ForecastCategories,
    IReadOnlyList<SbcOptionDto> SignatureStandards,
    IReadOnlyList<SbcOptionDto> SubscriptionActions,
    IReadOnlyList<SbcOptionDto> CommissionBases,
    IReadOnlyList<SbcOptionDto> PaymentProviders,
    IReadOnlyList<SbcOptionDto> RfmSegments,
    IReadOnlyList<SbcOptionDto> TenderFrameworks,
    IReadOnlyList<SbcOptionDto> BStockGrades,
    IReadOnlyList<SbcOptionDto> NpsCategories,
    IReadOnlyList<SbcOptionDto> WelfareRegimes);
