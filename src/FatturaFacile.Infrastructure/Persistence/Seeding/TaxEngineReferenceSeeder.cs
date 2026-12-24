// <copyright file="TaxEngineReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared reference data of the international tax engine (Laravel "TaxEngineReferenceDataSeeder"): the VAT / MWST codes of Switzerland and
/// the EU-27 with their rate intervals and the decision matrix. Idempotent: shared rows are updated in place and the rows of a company are never
/// touched. The figures are reference values to be verified against the national gazettes before production use.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class TaxEngineReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the reference data.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.tax-engine-reference.json";

    /// <inheritdoc/>
    public int Order => 88;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var data = SeedData.Read<ReferenceData>(Resource);
        await SeedCodesAsync(data.Codes, cancellationToken).ConfigureAwait(false);
        await SeedRulesAsync(data.Rules, cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SeedCodesAsync(IReadOnlyList<CodeSeed> seeds, CancellationToken cancellationToken)
    {
        var codes = await context.Set<TaxEngineVatCode>()
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == null && c.DeletedAt == null)
            .ToDictionaryAsync(c => c.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);
        var intervals = await context.Set<TaxEngineVatRateInterval>()
            .IgnoreQueryFilters()
            .Where(i => i.TenantId == null && i.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var byCode = intervals.ToLookup(i => i.VatCodeId);

        foreach (var seed in seeds)
        {
            if (!codes.TryGetValue(seed.Code, out var code))
            {
                code = new TaxEngineVatCode { Code = seed.Code };
                _ = context.Set<TaxEngineVatCode>().Add(code);
            }

            code.Country = seed.Country;
            code.Category = seed.Category;
            code.SortOrder = seed.Sort;
            code.IsActive = true;
            code.Names = JsonSerializer.Serialize(seed.Names);
            code.Wordings = JsonSerializer.Serialize(seed.Wordings);

            foreach (var interval in seed.Intervals)
            {
                var row = byCode[code.Id].FirstOrDefault(i => i.ValidFrom == interval.From);
                if (row is null)
                {
                    row = new TaxEngineVatRateInterval { VatCodeId = code.Id, ValidFrom = interval.From };
                    _ = context.Set<TaxEngineVatRateInterval>().Add(row);
                }

                row.ValidTo = interval.To;
                row.Rate = decimal.Parse(interval.Rate, System.Globalization.CultureInfo.InvariantCulture);
                row.EstvFormCode = interval.Estv;
                row.SdiNaturaCode = interval.Natura;
            }
        }
    }

    private async Task SeedRulesAsync(IReadOnlyList<RuleSeed> seeds, CancellationToken cancellationToken)
    {
        var rules = await context.Set<TaxEngineRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToDictionaryAsync(r => r.Key, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var seed in seeds)
        {
            if (!rules.Remove(seed.Key, out var rule))
            {
                rule = new TaxEngineRule { Key = seed.Key };
                _ = context.Set<TaxEngineRule>().Add(rule);
            }

            rule.Priority = seed.Priority;
            rule.SellerCountry = seed.Seller;
            rule.ShipFromCountry = seed.ShipFrom;
            rule.ShipToCountry = seed.ShipTo;
            rule.BuyerType = seed.Buyer;
            rule.ProductGroup = seed.Group;
            rule.RequiresOssExceeded = seed.Oss;
            rule.RequiresMailOrderExceeded = seed.MailOrder;
            rule.RequiresValidVies = seed.Vies;
            rule.MaxConsignmentValueEur = seed.MaxConsignment is null ? null : decimal.Parse(seed.MaxConsignment, System.Globalization.CultureInfo.InvariantCulture);
            rule.VatCode = seed.Code;
            rule.RateResolution = seed.Resolution;
            rule.Regime = seed.Regime;
            rule.Flags = JsonSerializer.Serialize(seed.Flags);
            rule.Names = JsonSerializer.Serialize(seed.Names);
            rule.Explanations = JsonSerializer.Serialize(seed.Explanations);
            rule.IsActive = true;
        }

        // A shared rule that left the matrix stays in the table but is no longer evaluated.
        foreach (var obsolete in rules.Values)
        {
            obsolete.IsActive = false;
        }
    }

    private sealed record ReferenceData(IReadOnlyList<CodeSeed> Codes, IReadOnlyList<RuleSeed> Rules);

    private sealed record IntervalSeed(DateOnly From, DateOnly? To, string Rate, string? Estv, string? Natura);

    private sealed record CodeSeed(string Code, string Country, string Category, int Sort, Dictionary<string, string> Names, Dictionary<string, string> Wordings, IReadOnlyList<IntervalSeed> Intervals);

    private sealed record RuleSeed(
        string Key,
        int Priority,
        string Seller,
        string ShipFrom,
        string ShipTo,
        string? Buyer,
        string? Group,
        bool? Oss,
        bool? MailOrder,
        bool? Vies,
        string? MaxConsignment,
        string? Code,
        string Resolution,
        string? Regime,
        IReadOnlyList<string> Flags,
        Dictionary<string, string> Names,
        Dictionary<string, string> Explanations);
}
