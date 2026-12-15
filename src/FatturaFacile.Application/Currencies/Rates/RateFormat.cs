// <copyright file="RateFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>The text of a rate and the mapping of a stored one.</summary>
public static class RateFormat
{
    /// <summary>Writes a rate with six decimals.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal rate) => Math.Round(rate, ExchangeRate.RateDecimals, MidpointRounding.AwayFromZero).ToString("0.000000", CultureInfo.InvariantCulture);

    /// <summary>Maps a stored rate.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The response.</returns>
    public static ExchangeRateDto Present(ExchangeRate rate)
    {
        ArgumentNullException.ThrowIfNull(rate);
        return new ExchangeRateDto(
            rate.Id,
            rate.Source,
            rate.Target,
            Text(rate.Rate),
            rate.RateType,
            rate.RateSource,
            rate.EffectiveDate,
            rate.IsDerived,
            string.Equals(rate.RateType, ExchangeRateTypes.Contract, StringComparison.Ordinal),
            rate.Version,
            rate.SupersededBy,
            rate.TenantId,
            rate.Reason,
            rate.ContractReference,
            rate.CreatedAt);
    }
}
