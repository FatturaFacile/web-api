// <copyright file="UsTaxJurisdictionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A sales tax jurisdiction with its rates as the API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="State">The state code.</param>
/// <param name="Level">The level.</param>
/// <param name="County">The county.</param>
/// <param name="City">The city.</param>
/// <param name="ZipPrefix">The ZIP prefix of a special district.</param>
/// <param name="IsActive">Whether the jurisdiction is used by the calculation.</param>
/// <param name="Rates">The rates, the latest first.</param>
public sealed record UsTaxJurisdictionDto(
    Guid Id,
    string Code,
    string Name,
    string State,
    string Level,
    string? County,
    string? City,
    string? ZipPrefix,
    bool IsActive,
    IReadOnlyList<UsTaxRateDto> Rates)
{
    /// <summary>
    /// Builds the DTO of a jurisdiction.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="rates">The rates of the jurisdiction.</param>
    /// <returns>The DTO.</returns>
    public static UsTaxJurisdictionDto From(UsTaxJurisdiction jurisdiction, IEnumerable<UsTaxRate> rates)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        ArgumentNullException.ThrowIfNull(rates);
        return new UsTaxJurisdictionDto(
            jurisdiction.Id,
            jurisdiction.Code,
            jurisdiction.Name,
            jurisdiction.State,
            jurisdiction.Level,
            jurisdiction.County,
            jurisdiction.City,
            jurisdiction.ZipPrefix,
            jurisdiction.IsActive,
            [.. rates.OrderByDescending(r => r.EffectiveFrom).ThenBy(r => r.Id).Select(UsTaxRateDto.From)]);
    }
}
