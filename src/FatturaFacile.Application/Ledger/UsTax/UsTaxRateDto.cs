// <copyright file="UsTaxRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A sales tax rate of a jurisdiction as the API returns it: the percentage is a fixed-decimal text and the days are "Y-m-d".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="JurisdictionId">The jurisdiction.</param>
/// <param name="RatePercent">The rate in percent, with four decimals.</param>
/// <param name="EffectiveFrom">The first day the rate is in force.</param>
/// <param name="EffectiveTo">The last day the rate is in force, or <see langword="null"/>.</param>
/// <param name="AppliesToShipping">Whether the rate applies to the shipping charge.</param>
public sealed record UsTaxRateDto(Guid Id, Guid JurisdictionId, string RatePercent, string EffectiveFrom, string? EffectiveTo, bool AppliesToShipping)
{
    /// <summary>
    /// Builds the DTO of a rate.
    /// </summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The DTO.</returns>
    public static UsTaxRateDto From(UsTaxRate rate)
    {
        ArgumentNullException.ThrowIfNull(rate);
        return new UsTaxRateDto(
            rate.Id,
            rate.JurisdictionId,
            VatSettlementDto.Four(rate.RatePercent),
            LedgerDateFormat.Day(rate.EffectiveFrom),
            rate.EffectiveTo is { } to ? LedgerDateFormat.Day(to) : null,
            rate.AppliesToShipping);
    }
}
