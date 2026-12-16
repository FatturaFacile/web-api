// <copyright file="CurrencySettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>
/// Reads the currency settings of the company with the defaults applied (Laravel "CurrencySettingsRepository"): the functional currency
/// comes from the company, the active currencies default to CHF, EUR, USD and GBP plus the functional one, the unrealised gains follow
/// the ledger choice (a Swiss company books them to a provision by default) and the VAT method follows the country.
/// </summary>
/// <param name="settings">The stored settings.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="gainPolicy">The default treatment of the unrealised gains.</param>
public sealed class CurrencySettingsReader(
    IRepository<CurrencySetting> settings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    AccountingCurrency currency,
    UnrealisedGainPolicy gainPolicy)
{
    /// <summary>The threshold of the daily movement alert until the company chooses, in percent.</summary>
    public const decimal DefaultAlertThreshold = 2.00m;

    /// <summary>The currencies a company has active until it chooses.</summary>
    public static readonly IReadOnlyList<string> DefaultActiveCurrencies = ["CHF", "EUR", "USD", "GBP"];

    /// <summary>Gets the stored settings of the company, if it saved any.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings, or <see langword="null"/>.</returns>
    public async Task<CurrencySetting?> FindAsync(CancellationToken cancellationToken) =>
        (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Gets the country of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO code, "IT" when the company has none.</returns>
    public async Task<string> CountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrEmpty(tenant?.Country) ? "IT" : tenant.Country.ToUpperInvariant();
    }

    /// <summary>Gets the settings with every default applied.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The effective settings.</returns>
    public async Task<EffectiveCurrencySettings> EffectiveAsync(CancellationToken cancellationToken)
    {
        var stored = await FindAsync(cancellationToken).ConfigureAwait(false);
        var country = await CountryAsync(cancellationToken).ConfigureAwait(false);
        var functional = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var active = (stored is null ? DefaultActiveCurrencies : stored.ActiveCurrencies)
            .Append(functional)
            .Select(c => c.ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        var allowed = CurrencyVatPolicy.AllowedMethods(country);
        var method = stored?.VatRateMethod ?? allowed[0];
        var treatment = stored?.UnrealizedGainTreatment ?? await gainPolicy.ResolveAsync(cancellationToken).ConfigureAwait(false);
        return new EffectiveCurrencySettings(
            country,
            functional,
            active,
            stored is null ? DefaultAlertThreshold : stored.AlertThresholdPercent,
            treatment,
            allowed.Contains(method, StringComparer.Ordinal) ? method : allowed[0],
            stored?.UnrealizedGainAccountId,
            stored?.UnrealizedLossAccountId,
            stored?.UnrealizedGainProvisionAccountId);
    }
}
