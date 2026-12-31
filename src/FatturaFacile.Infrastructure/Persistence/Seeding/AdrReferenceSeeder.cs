// <copyright file="AdrReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>Seeds the starter ADR UN catalogue and mixed loading rules (reference values for the dangerous goods safety adviser to check).</summary>
/// <param name="context">The database context.</param>
public sealed class AdrReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded data.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.adr-reference.json";

    /// <inheritdoc/>
    public int Order => 89;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var data = SeedData.Read<ReferenceData>(Resource);
        var keys = await context.Set<AdrUnCatalogEntry>()
            .IgnoreQueryFilters()
            .Where(e => e.TenantId == null)
            .Select(e => e.CatalogKey)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var known = keys.ToHashSet(StringComparer.Ordinal);
        foreach (var seed in data.Entries)
        {
            var key = seed.Un + "-" + (seed.Pg ?? "X");
            if (known.Contains(key))
            {
                continue;
            }

            _ = context.Set<AdrUnCatalogEntry>().Add(new AdrUnCatalogEntry
            {
                CatalogKey = key,
                UnNumber = seed.Un,
                PackingGroup = seed.Pg,
                ProperShippingNameIt = seed.It,
                ProperShippingNameDe = seed.De,
                ProperShippingNameFr = seed.Fr,
                ProperShippingNameEn = seed.En,
                HazardClass = seed.Cls,
                ClassificationCode = seed.Code,
                Labels = [.. seed.Labels],
                TunnelRestrictionCode = seed.Tunnel,
                TransportCategory = seed.Category,
                QuantityBasis = seed.Basis,
                LqMaxQuantity = seed.Lq,
                LqUnit = seed.LqUnit,
                EqCode = seed.Eq,
                EnvironmentalHazard = seed.Environmental,
                RequiresTechnicalName = seed.Nos,
            });
        }

        var rules = await context.Set<AdrMixedLoadingRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var seed in data.Rules.Where(s => !rules.Exists(r => IsSame(r, s))))
        {
            _ = context.Set<AdrMixedLoadingRule>().Add(new AdrMixedLoadingRule { ClassA = seed.A, ClassB = seed.B, Rule = seed.Rule, ReasonCode = seed.Reason, Source = seed.Source });
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static bool IsSame(AdrMixedLoadingRule rule, RuleSeed seed) =>
        string.Equals(rule.ClassA, seed.A, StringComparison.Ordinal)
        && string.Equals(rule.ClassB, seed.B, StringComparison.Ordinal)
        && string.Equals(rule.Source, seed.Source, StringComparison.Ordinal);

    private sealed record ReferenceData(IReadOnlyList<EntrySeed> Entries, IReadOnlyList<RuleSeed> Rules);

    private sealed record EntrySeed(
        string Un,
        string? Pg,
        string It,
        string De,
        string Fr,
        string En,
        string Cls,
        string Code,
        IReadOnlyList<string> Labels,
        string Tunnel,
        int Category,
        string Basis,
        decimal? Lq,
        string? LqUnit,
        string Eq,
        bool Environmental,
        bool Nos);

    private sealed record RuleSeed(string A, string B, string Rule, string Reason, string Source);
}
