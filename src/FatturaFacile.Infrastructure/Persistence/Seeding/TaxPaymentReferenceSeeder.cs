// <copyright file="TaxPaymentReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global codici tributo and statutory legal interest rates of the tax payment compliance module (Laravel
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
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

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
}
