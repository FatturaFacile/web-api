// <copyright file="TaxPaymentReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global codici tributo, statutory legal interest rates, ravvedimento bands and Swiss authority rules of the tax payment compliance module (Laravel
/// "TaxPaymentComplianceReferenceSeeder"), idempotent. The descriptions are the "TAXPAY.CODE.*" texts of the built-in dictionaries.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class TaxPaymentReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 86;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedCodesAsync(cancellationToken).ConfigureAwait(false);
        await SeedRatesAsync(cancellationToken).ConfigureAwait(false);
        await SeedTiersAsync(cancellationToken).ConfigureAwait(false);
        await SeedSwissRulesAsync(cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string Key(TaxSwissAuthorityRule rule) =>
        string.Create(CultureInfo.InvariantCulture, $"{rule.AuthorityLevel}|{rule.CantonCode}|{rule.VatMethod}|{rule.TaxYearFrom}");

    private async Task SeedCodesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<TaxPaymentCode>()
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == null)
            .ToDictionaryAsync(c => c.Section + "|" + c.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in TaxPaymentReferenceData.TaxCodes())
        {
            if (!existing.TryGetValue(row.Section + "|" + row.Code, out var entity))
            {
                entity = new TaxPaymentCode { Code = row.Code, Section = row.Section };
                entity.AssignTenant(tenantId: null);
                _ = context.Set<TaxPaymentCode>().Add(entity);
            }

            entity.TaxGroup = row.Group;
            entity.TranslationKey = "TAXPAY.CODE." + row.Code;
            entity.RequiresRateazione = row.Flags.Contains('R', StringComparison.Ordinal);
            entity.RequiresMese = row.Flags.Contains('M', StringComparison.Ordinal);
            entity.RequiresAnno = row.Flags.Contains('A', StringComparison.Ordinal);
            entity.RequiresCodiceEnte = row.Flags.Contains('E', StringComparison.Ordinal);
            entity.RequiresMatricola = row.Flags.Contains('X', StringComparison.Ordinal);
            entity.AllowedDebit = row.Flags.Contains('D', StringComparison.Ordinal);
            entity.AllowedCredit = row.Flags.Contains('C', StringComparison.Ordinal);
            entity.PenaltyTaxCode = row.Penalty;
            entity.InterestTaxCode = row.Interest;
            entity.IsRavvedimentoCode = string.Equals(row.Group, "ravvedimento", StringComparison.Ordinal);
            entity.IsActive = true;
        }
    }

    private async Task SeedRatesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<TaxLegalInterestRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .ToDictionaryAsync(r => r.ValidFrom, cancellationToken)
            .ConfigureAwait(false);

        foreach (var (from, to, percent, reference) in TaxPaymentReferenceData.LegalInterestRates())
        {
            if (!existing.TryGetValue(from, out var rate))
            {
                rate = new TaxLegalInterestRate { ValidFrom = from };
                rate.AssignTenant(tenantId: null);
                _ = context.Set<TaxLegalInterestRate>().Add(rate);
            }

            rate.ValidTo = to;
            rate.AnnualPercent = percent;
            rate.LegalReference = reference;
        }
    }

    private async Task SeedTiersAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<TaxRavvedimentoTierRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .ToDictionaryAsync(r => r.Regime + "|" + r.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in TaxPaymentReferenceData.RavvedimentoTiers())
        {
            if (!existing.ContainsKey(row.Regime + "|" + row.Code))
            {
                row.AssignTenant(tenantId: null);
                _ = context.Set<TaxRavvedimentoTierRule>().Add(row);
            }
        }
    }

    private async Task SeedSwissRulesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<TaxSwissAuthorityRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var keys = existing.Select(Key).ToHashSet(StringComparer.Ordinal);

        foreach (var row in TaxPaymentReferenceData.SwissRules().Where(r => !keys.Contains(Key(r))))
        {
            row.AssignTenant(tenantId: null);
            _ = context.Set<TaxSwissAuthorityRule>().Add(row);
        }
    }
}
