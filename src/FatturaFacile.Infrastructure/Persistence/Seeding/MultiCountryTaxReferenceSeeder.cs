// <copyright file="MultiCountryTaxReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared catalogue of the multi-country tax engine (Laravel "MultiCountryTaxEngineSeeder"): jurisdictions, historized rates and the rule
/// matrix. Idempotent: shared rows are updated in place and the rows of a company are never touched. The figures are reference values to be
/// verified against the national gazettes before production use.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class MultiCountryTaxReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the reference data.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.multi-country-tax-reference.json";

    /// <inheritdoc/>
    public int Order => 89;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var data = SeedData.Read<ReferenceData>(Resource);
        var jurisdictions = await SeedJurisdictionsAsync(data.Jurisdictions, cancellationToken).ConfigureAwait(false);
        await SeedRatesAsync(data.Rates, jurisdictions, cancellationToken).ConfigureAwait(false);
        await SeedRulesAsync(data.Rules, cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<Dictionary<string, TaxJurisdiction>> SeedJurisdictionsAsync(IReadOnlyList<JurisdictionSeed> seeds, CancellationToken cancellationToken)
    {
        var rows = await context.Set<TaxJurisdiction>()
            .IgnoreQueryFilters()
            .ToDictionaryAsync(j => j.CountryCode, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);
        foreach (var seed in seeds)
        {
            if (!rows.TryGetValue(seed.Code, out var row))
            {
                row = new TaxJurisdiction { CountryCode = seed.Code };
                rows.Add(seed.Code, row);
                _ = context.Set<TaxJurisdiction>().Add(row);
            }

            row.NameKey = "TAX_ENGINE.JURISDICTION." + seed.Code;
            row.CurrencyCode = seed.Currency;
            row.IsEuMember = seed.Eu;
            row.IsEeaMember = seed.Eu;
            row.OssSupported = seed.Eu;
            row.IossSupported = seed.Eu;
            row.DistanceSellingThresholdEur = seed.Eu ? 10_000m : null;
            row.MailOrderThresholdLocal = seed.MailOrder;
            row.PeppolSchemeId = seed.Peppol;
            row.IsActive = true;
        }

        return rows;
    }

    private async Task SeedRatesAsync(IReadOnlyList<RateSeed> seeds, Dictionary<string, TaxJurisdiction> jurisdictions, CancellationToken cancellationToken)
    {
        var rows = await context.Set<TaxJurisdictionRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var seed in seeds)
        {
            var jurisdictionId = jurisdictions[seed.Country].Id;
            var row = rows.Find(r => r.JurisdictionId == jurisdictionId && string.Equals(r.RateType, seed.Type, StringComparison.Ordinal) && r.ValidFrom == seed.From);
            if (row is null)
            {
                row = new TaxJurisdictionRate { JurisdictionId = jurisdictionId, RateType = seed.Type, ValidFrom = seed.From };
                _ = context.Set<TaxJurisdictionRate>().Add(row);
            }

            row.RatePercentage = seed.Rate;
            row.Uncl5305CategoryCode = seed.Category;
            row.NaturaIvaCode = seed.Natura;
            row.VatexCode = seed.Vatex;
            row.ValidTo = seed.To;
            row.DescriptionKey = seed.Key;
            row.LegalReference = seed.Legal;
            row.IsActive = true;
        }
    }

    private async Task SeedRulesAsync(IReadOnlyList<RuleSeed> seeds, CancellationToken cancellationToken)
    {
        var rows = await context.Set<TaxMatrixRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var seed in seeds)
        {
            var row = rows.Find(r => string.Equals(r.RuleCode, seed.Code, StringComparison.Ordinal));
            if (row is null)
            {
                row = new TaxMatrixRule { RuleCode = seed.Code };
                _ = context.Set<TaxMatrixRule>().Add(row);
            }

            row.SellerCountry = seed.Seller;
            row.BuyerCountry = seed.Buyer;
            row.BuyerCountryGroup = seed.Group;
            row.BuyerType = seed.BuyerType;
            row.VatValidationStatus = seed.Vat;
            row.ProductCategory = seed.Category;
            row.Regime = seed.Regime;
            row.RateType = seed.RateType;
            row.Uncl5305CategoryCode = seed.Uncl;
            row.NaturaIvaCode = seed.Natura;
            row.VatexCode = seed.Vatex;
            row.ExemptionReasonKey = seed.Exemption;
            row.LegalNoticeKey = seed.Notice;
            row.ThresholdAmount = seed.Threshold;
            row.ThresholdCurrency = seed.ThresholdCurrency;
            row.Priority = seed.Priority;
            row.ValidFrom = seed.From;
            row.ValidTo = null;
            row.IsActive = true;
        }
    }

    private sealed record ReferenceData(IReadOnlyList<JurisdictionSeed> Jurisdictions, IReadOnlyList<RateSeed> Rates, IReadOnlyList<RuleSeed> Rules);

    private sealed record JurisdictionSeed(string Code, string Currency, string? Peppol, bool Eu, decimal? MailOrder);

    private sealed record RateSeed(string Country, string Type, decimal Rate, string Category, string? Natura, string? Vatex, DateOnly From, DateOnly? To, string Key, string Legal);

    private sealed record RuleSeed(
        string Code,
        string Seller,
        string? Buyer,
        string Group,
        string BuyerType,
        string Vat,
        string Category,
        string Regime,
        string RateType,
        string Uncl,
        string? Natura,
        string? Vatex,
        string? Exemption,
        string? Notice,
        decimal? Threshold,
        string? ThresholdCurrency,
        int Priority,
        DateOnly From);
}
