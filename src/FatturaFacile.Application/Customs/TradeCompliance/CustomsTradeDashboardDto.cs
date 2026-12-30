// <copyright file="CustomsTradeDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>The numbers of the foreign trade dashboard.</summary>
/// <param name="ByDirection">Declarations per type.</param>
/// <param name="ByRegime">Declarations per customs system.</param>
/// <param name="ByStatus">Declarations per status.</param>
/// <param name="ByStage">Declarations per stage of the customs file; cancelled ones are left out.</param>
/// <param name="TransitOverdue">Transits past their time limit and not discharged.</param>
/// <param name="MissingEvv">Accepted exports without proof.</param>
public sealed record CustomsTradeDashboardDto(
    IReadOnlyDictionary<string, int> ByDirection,
    IReadOnlyDictionary<string, int> ByRegime,
    IReadOnlyDictionary<string, int> ByStatus,
    IReadOnlyDictionary<string, int> ByStage,
    int TransitOverdue,
    IReadOnlyList<CustomsMissingProofDto> MissingEvv);
