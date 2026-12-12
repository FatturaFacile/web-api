// <copyright file="PortfolioStampRuleSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global stamp duty rules of the bills (Laravel "BillsPortfolioReferenceSeeder"): Italy 12 per mille on the pagherò and the payable
/// bills and 11 per mille on the accepted drafts, on every 100 euro or fraction; Switzerland a configurable rule with no duty. The posting
/// accounts need no rows: the built-in accounts of the roles are the defaults.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class PortfolioStampRuleSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string Italy = "IT";
    private const string Switzerland = "CH";
    private const string SwissReference = "Art. 990 ff. CO: nessuna imposta federale prevista, regola configurabile";

    /// <inheritdoc/>
    public int Order => 66;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<PortfolioStampRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var (country, type, rate, reference) in Definitions())
        {
            var rule = existing.Find(r => string.Equals(r.Country, country, StringComparison.Ordinal) && string.Equals(r.EffectType, type, StringComparison.Ordinal));
            if (rule is null)
            {
                rule = new PortfolioStampRule(country, type);
                _ = context.Set<PortfolioStampRule>().Add(rule);
            }

            rule.SetDuty(rate, string.Equals(country, Italy, StringComparison.Ordinal) ? 100m : 0m, 0m);
            rule.SetValidity(validFrom: null, validTo: null, isActive: true, reference);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static (string Country, string Type, decimal Rate, string Reference)[] Definitions() =>
    [
        (Italy, EffectTypes.PromissoryNote, 12m, "DPR 642/1972, tariffa allegata: cambiale pagherò, 12 per mille"),
        (Italy, EffectTypes.AcceptedDraft, 11m, "DPR 642/1972, tariffa allegata: cambiale tratta, 11 per mille"),
        (Italy, EffectTypes.PayableBill, 12m, "DPR 642/1972, tariffa allegata: pagherò cambiario emesso, 12 per mille"),
        (Switzerland, EffectTypes.PromissoryNote, 0m, SwissReference),
        (Switzerland, EffectTypes.AcceptedDraft, 0m, SwissReference),
        (Switzerland, EffectTypes.PayableBill, 0m, SwissReference),
    ];
}
