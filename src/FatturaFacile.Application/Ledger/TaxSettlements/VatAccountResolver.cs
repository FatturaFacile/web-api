// <copyright file="VatAccountResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The ledger accounts the VAT figures are read from (Laravel "VatAccountResolver"): the ones of the VAT settings together with
/// the tax accounts of the VAT codes, and when a side has none, the standard codes of the charts of the country. Nothing is created.
/// </summary>
/// <param name="settings">The VAT settings.</param>
/// <param name="vatCodes">The VAT codes.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="tenants">The tenants, for the country.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class VatAccountResolver(
    IRepository<VatTaxSetting> settings,
    IRepository<LedgerVatCode> vatCodes,
    IRepository<LedgerAccount> accounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    private static readonly string[] DefaultOutputCodes = ["2200"];

    private static readonly string[] DefaultInputCodes = ["1400"];

    private static readonly Dictionary<string, string[]> OutputCodes = new(StringComparer.Ordinal)
    {
        ["FR"] = ["44571"],
        ["ES"] = ["477"],
        ["DE"] = ["1771", "1776", "3801", "3806"],
    };

    private static readonly Dictionary<string, string[]> InputCodes = new(StringComparer.Ordinal)
    {
        ["CH"] = ["1400", "1170"],
        ["FR"] = ["44562", "44566"],
        ["ES"] = ["472", "4721"],
        ["DE"] = ["1571", "1576", "1401", "1406"],
    };

    /// <summary>
    /// Reads the VAT settings of the tenant as stored, or the defaults.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<VatTaxSettingValues> SettingsAsync(CancellationToken cancellationToken) =>
        ((await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting()).ToValues();

    /// <summary>
    /// Completes the VAT settings with the accounts that are really read.
    /// </summary>
    /// <param name="values">The VAT settings.</param>
    /// <param name="country">The country whose standard codes apply, or <see langword="null"/> for the one of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings with the output and input accounts.</returns>
    public Task<VatTaxSettingValues> EffectiveAsync(VatTaxSettingValues values, string? country, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return EffectiveCoreAsync(values, country, cancellationToken);
    }

    private async Task<VatTaxSettingValues> EffectiveCoreAsync(VatTaxSettingValues values, string? country, CancellationToken cancellationToken)
    {
        var jurisdiction = (country ?? await TenantCountryAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
        var codes = await vatCodes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return values with
        {
            OutputVatAccountIds = await SideAsync(values.OutputVatAccountIds, codes.Select(c => c.SalesTaxAccountId), OutputCodes.GetValueOrDefault(jurisdiction, DefaultOutputCodes), cancellationToken).ConfigureAwait(false),
            InputVatAccountIds = await SideAsync(values.InputVatAccountIds, codes.Select(c => c.PurchaseTaxAccountId), InputCodes.GetValueOrDefault(jurisdiction, DefaultInputCodes), cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<IReadOnlyList<string>> SideAsync(IReadOnlyList<string> configured, IEnumerable<Guid?> ofCodes, string[] standard, CancellationToken cancellationToken)
    {
        List<string> ids = [.. configured, .. ofCodes.OfType<Guid>().Select(id => id.ToString())];
        if (ids.Count == 0)
        {
            var wanted = standard.ToList();
            var found = await accounts.ListAsync(a => wanted.Contains(a.AccountCode), cancellationToken).ConfigureAwait(false);
            ids = [.. found.Select(a => a.Id.ToString())];
        }

        return [.. ids.Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private async Task<string> TenantCountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant?.Country ?? string.Empty;
    }
}
