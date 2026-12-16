// <copyright file="EffectiveCurrencySettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>The currency settings of a company with every default applied.</summary>
/// <param name="Country">The country of the company.</param>
/// <param name="FunctionalCurrency">The currency of the books.</param>
/// <param name="ActiveCurrencies">The active currencies, the functional one among them.</param>
/// <param name="AlertThresholdPercent">The threshold of the daily movement alert.</param>
/// <param name="GainTreatment">The treatment of the unrealised gains.</param>
/// <param name="VatRateMethod">The VAT rate method.</param>
/// <param name="GainAccountId">The account of the unrealised gains.</param>
/// <param name="LossAccountId">The account of the unrealised losses.</param>
/// <param name="GainProvisionAccountId">The account that holds the gains kept back.</param>
public sealed record EffectiveCurrencySettings(
    string Country,
    string FunctionalCurrency,
    IReadOnlyList<string> ActiveCurrencies,
    decimal? AlertThresholdPercent,
    string GainTreatment,
    string VatRateMethod,
    Guid? GainAccountId,
    Guid? LossAccountId,
    Guid? GainProvisionAccountId);
