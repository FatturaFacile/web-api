// <copyright file="TaxThresholdTracker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// The two cross-border thresholds computed from the ledger: EUR 10,000 of intra-Community distance sales and TBE services to consumers, and
/// CHF 100,000 of Swiss mail-order supplies of a seller outside Switzerland; the current or the preceding year, or an option, exceeds them.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="transactions">The ledger.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class TaxThresholdTracker(
    IRepository<TaxEngineSettings> settings,
    IRepository<TaxEngineTransaction> transactions,
    IRepository<Tenant> companies,
    ITenantProvider tenantProvider)
{
    /// <summary>The EU OSS threshold in euro.</summary>
    public const decimal OssThresholdEur = 10_000m;

    /// <summary>The Swiss mail-order threshold in francs.</summary>
    public const decimal MailOrderThresholdChf = 100_000m;

    private static readonly string[] GoodsGroups = [TaxProductGroups.StandardGoods, TaxProductGroups.FoodBooksReduced];

    private static readonly string[] OssGroups = [TaxProductGroups.StandardGoods, TaxProductGroups.FoodBooksReduced, TaxProductGroups.DigitalServicesTbe];

    /// <summary>Determines whether a line is an intra-Community supply to a consumer that counts toward the OSS threshold.</summary>
    /// <param name="buyerType">The buyer type.</param>
    /// <param name="productGroup">The product group.</param>
    /// <param name="sellerCountry">The seller.</param>
    /// <param name="shipToCountry">The destination.</param>
    /// <returns><see langword="true"/> when it counts.</returns>
    public static bool CountsTowardOss(string buyerType, string productGroup, string sellerCountry, string shipToCountry) =>
        string.Equals(buyerType, TaxBuyerTypes.Consumer, StringComparison.Ordinal)
        && OssGroups.Contains(productGroup, StringComparer.Ordinal)
        && IsDistanceSale(sellerCountry, shipToCountry);

    /// <summary>Determines whether a line is a supply of goods into Switzerland that counts toward the mail-order threshold.</summary>
    /// <param name="productGroup">The product group.</param>
    /// <param name="sellerCountry">The seller.</param>
    /// <param name="shipToCountry">The destination.</param>
    /// <returns><see langword="true"/> when it counts.</returns>
    public static bool CountsTowardMailOrder(string productGroup, string sellerCountry, string shipToCountry) =>
        GoodsGroups.Contains(productGroup, StringComparer.Ordinal)
        && string.Equals(shipToCountry, "CH", StringComparison.Ordinal)
        && !string.Equals(sellerCountry, "CH", StringComparison.Ordinal);

    /// <summary>Gets the stored settings, or the unsaved defaults of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<TaxEngineSettings> SettingsAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            return rows[0];
        }

        var company = await CompanyAsync(cancellationToken).ConfigureAwait(false);
        return new TaxEngineSettings
        {
            FiscalCountry = company?.Country is { Length: 2 } country ? country.ToUpperInvariant() : "IT",
            VatIdentificationNumber = company?.VatNumber,
        };
    }

    /// <summary>Gets the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company, or <see langword="null"/>.</returns>
    public async Task<Tenant?> CompanyAsync(CancellationToken cancellationToken) =>
        tenantProvider.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;

    /// <summary>Gets the thresholds on a day.</summary>
    /// <param name="day">The day.</param>
    /// <param name="pendingEur">The euro amount of a supply about to be recorded.</param>
    /// <param name="pendingChf">The franc amount of a supply about to be recorded.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The thresholds.</returns>
    public async Task<TaxThresholdsDto> StateAsync(DateOnly day, decimal pendingEur, decimal pendingChf, CancellationToken cancellationToken)
    {
        var company = await SettingsAsync(cancellationToken).ConfigureAwait(false);
        var from = new DateOnly(day.Year - 1, 1, 1);
        var rows = await transactions.ListAsync(t => t.SupplyDate >= from && t.SupplyDate <= day, cancellationToken).ConfigureAwait(false);
        var eu = rows.Where(t => CountsTowardOss(t.BuyerType, t.ProductGroup, t.SellerCountry, t.ShipToCountry)).ToList();
        var ch = rows.Where(t => CountsTowardMailOrder(t.ProductGroup, t.SellerCountry, t.ShipToCountry)).ToList();
        var euCurrent = eu.Where(t => t.SupplyDate.Year == day.Year).Sum(t => t.NetAmountEur) + pendingEur;
        var chCurrent = ch.Where(t => t.SupplyDate.Year == day.Year).Sum(t => t.NetAmountChf) + pendingChf;
        var euPrevious = eu.Where(t => t.SupplyDate.Year < day.Year).Sum(t => t.NetAmountEur);
        var chPrevious = ch.Where(t => t.SupplyDate.Year < day.Year).Sum(t => t.NetAmountChf);
        return new TaxThresholdsDto(
            company.OssVoluntaryOptIn || euCurrent > OssThresholdEur || euPrevious > OssThresholdEur,
            company.ChMailOrderOptIn || chCurrent > MailOrderThresholdChf || chPrevious > MailOrderThresholdChf,
            euCurrent,
            chCurrent,
            company.OssVoluntaryOptIn,
            company.ChMailOrderOptIn,
            OssThresholdEur,
            MailOrderThresholdChf);
    }

    private static bool IsDistanceSale(string sellerCountry, string shipToCountry) =>
        sellerCountry is not "CH" && !string.Equals(sellerCountry, shipToCountry, StringComparison.Ordinal) && EuMemberStates.Contains(shipToCountry);
}
