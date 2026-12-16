// <copyright file="CurrencySettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>The currency settings of the company (Laravel "CurrencySettingsResource").</summary>
/// <param name="FunctionalCurrency">The currency of the books.</param>
/// <param name="ActiveCurrencies">The active currencies.</param>
/// <param name="AlertThresholdPercent">The threshold of the daily movement alert, with two decimals.</param>
/// <param name="UnrealizedGainTreatment">The treatment of the unrealised gains.</param>
/// <param name="VatRateMethod">The VAT rate method.</param>
/// <param name="RevaluationAccounts">The accounts of the differences.</param>
public sealed record CurrencySettingsDto(
    string FunctionalCurrency,
    IReadOnlyList<string> ActiveCurrencies,
    string? AlertThresholdPercent,
    string UnrealizedGainTreatment,
    string VatRateMethod,
    RevaluationAccountsDto RevaluationAccounts)
{
    /// <summary>Presents the settings.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The resource.</returns>
    public static CurrencySettingsDto From(EffectiveCurrencySettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new CurrencySettingsDto(
            settings.FunctionalCurrency,
            settings.ActiveCurrencies,
            settings.AlertThresholdPercent?.ToString("0.00", CultureInfo.InvariantCulture),
            settings.GainTreatment,
            settings.VatRateMethod,
            new RevaluationAccountsDto(settings.GainAccountId, settings.LossAccountId, settings.GainProvisionAccountId));
    }
}
