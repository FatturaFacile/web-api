// <copyright file="PortfolioDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>The codes of the module the screens translate, with the transitions of the state machine.</summary>
/// <param name="EffectTypes">The instruments.</param>
/// <param name="Directions">The directions.</param>
/// <param name="Statuses">The statuses.</param>
/// <param name="Transitions">The allowed moves by direction and status.</param>
/// <param name="ListTypes">The bank lists.</param>
/// <param name="ListStatuses">The statuses of the lists.</param>
/// <param name="DossierKinds">The kinds of unpaid cases.</param>
/// <param name="RecoveryStatuses">The recovery statuses.</param>
/// <param name="StampStatuses">The stamp compliance statuses.</param>
/// <param name="TrafficLights">The lights of the bank ceiling.</param>
/// <param name="StampCountry">The country of the company.</param>
/// <param name="Countries">The countries with a stamp rule.</param>
public sealed record PortfolioDictionaryDto(
    IReadOnlyList<EffectTypeDto> EffectTypes,
    IReadOnlyList<string> Directions,
    IReadOnlyList<string> Statuses,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>> Transitions,
    IReadOnlyList<ListTypeDto> ListTypes,
    IReadOnlyList<string> ListStatuses,
    IReadOnlyList<string> DossierKinds,
    IReadOnlyList<string> RecoveryStatuses,
    IReadOnlyList<string> StampStatuses,
    IReadOnlyList<string> TrafficLights,
    string StampCountry,
    IReadOnlyList<string> Countries);
