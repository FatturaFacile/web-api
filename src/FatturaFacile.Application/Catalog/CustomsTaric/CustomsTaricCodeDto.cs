// <copyright file="CustomsTaricCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// A customs tariff code as exposed by the API (Laravel "CustomsTaricCodeResource").
/// </summary>
/// <param name="Id">The code identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Level">The level: "HS6", "CN8" or "TARIC10".</param>
/// <param name="Chapter">The two-digit chapter.</param>
/// <param name="Description">The descriptions by locale.</param>
/// <param name="SupplementaryUnit">The supplementary unit.</param>
/// <param name="DutyRateNotes">The free notes on the duty rate.</param>
/// <param name="IsActive">Whether the code is in use.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="DutyRatePercent">The ad valorem duty rate, serialized with four decimals.</param>
/// <param name="DutySpecificAmount">The specific duty amount, serialized with four decimals.</param>
/// <param name="DutySpecificCurrency">The currency of the specific duty.</param>
/// <param name="DutySpecificUnit">The unit of the specific duty.</param>
/// <param name="Measures">The tariff measures.</param>
/// <param name="Source">The origin of the row.</param>
/// <param name="ImportedAt">When the row was imported.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
public sealed record CustomsTaricCodeDto(
    Guid Id,
    string Code,
    string Level,
    string Chapter,
    IReadOnlyDictionary<string, string> Description,
    string? SupplementaryUnit,
    string? DutyRateNotes,
    bool IsActive,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    [property: FixedScaleDecimal(4)] decimal? DutyRatePercent,
    [property: FixedScaleDecimal(4)] decimal? DutySpecificAmount,
    string? DutySpecificCurrency,
    string? DutySpecificUnit,
    IReadOnlyList<TaricMeasure> Measures,
    string? Source,
    DateTime? ImportedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
