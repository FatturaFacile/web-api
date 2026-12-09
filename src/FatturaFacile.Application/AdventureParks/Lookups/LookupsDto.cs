// <copyright file="LookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Workshops;

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// The lookups of the park screens: enumerations, size table, park configuration, workshops, checklist keys and waiver versions
/// (no labels: the clients translate the keys).
/// </summary>
/// <param name="Sizes">The size table.</param>
/// <param name="PpeCategories">The equipment categories.</param>
/// <param name="PpeStatuses">The equipment statuses.</param>
/// <param name="PpeSizes">The equipment sizes.</param>
/// <param name="InspectionTypes">The inspection types.</param>
/// <param name="InspectionOutcomes">The inspection outcomes.</param>
/// <param name="TicketStatuses">The ticket statuses.</param>
/// <param name="PaymentStatuses">The payment statuses.</param>
/// <param name="SchoolStatuses">The school booking statuses.</param>
/// <param name="WristbandColors">The wristband colours of the park.</param>
/// <param name="Config">The operating parameters.</param>
/// <param name="Workshops">The workshops of the catalogue.</param>
/// <param name="DailyCheckItems">The points of the daily opening check.</param>
/// <param name="AnnualCheckItems">The points of the annual inspection.</param>
/// <param name="Waiver">The waiver versions and languages.</param>
public sealed record LookupsDto(
    IReadOnlyList<SizeLookupDto> Sizes,
    IReadOnlyList<string> PpeCategories,
    IReadOnlyList<string> PpeStatuses,
    IReadOnlyList<string> PpeSizes,
    IReadOnlyList<string> InspectionTypes,
    IReadOnlyList<string> InspectionOutcomes,
    IReadOnlyList<string> TicketStatuses,
    IReadOnlyList<string> PaymentStatuses,
    IReadOnlyList<string> SchoolStatuses,
    IReadOnlyList<string> WristbandColors,
    ParkConfigLookupDto Config,
    IReadOnlyList<WorkshopDto> Workshops,
    IReadOnlyList<LookupKeyDto> DailyCheckItems,
    IReadOnlyList<LookupKeyDto> AnnualCheckItems,
    WaiverLookupDto Waiver);
