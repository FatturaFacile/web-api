// <copyright file="CustomsMasterDataSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the generic customs code tables of countries, packaging types and document types (Laravel "CustomsReferenceSeeder"),
/// taken from the BAZG e-dec files (domains version 00427, country codes version 00186): a code with several validity periods
/// keeps the one ending last. Only codes that never existed as generic rows are added; company rows are not touched. The
/// tariff numbers are not seeded, as in Laravel.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class CustomsMasterDataSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the code tables.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.customs-master-data.json";

    /// <summary>The source recorded on the seeded rows.</summary>
    public const string Source = "bazg_edec";

    /// <inheritdoc/>
    public int Order => 91;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var keys = await context.Set<CustomsMasterRecord>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null)
            .Select(r => new { r.DataType, r.Code })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var existing = keys.Select(k => (k.DataType, k.Code)).ToHashSet();

        foreach (var seed in SeedData.Read<List<CustomsMasterRecordSeed>>(Resource).Where(s => !existing.Contains((s.DataType, s.Code))))
        {
            _ = context.Set<CustomsMasterRecord>().Add(new CustomsMasterRecord
            {
                DataType = seed.DataType,
                Code = seed.Code,
                NameDe = seed.NameDe,
                NameFr = seed.NameFr,
                NameIt = seed.NameIt,
                NameEn = seed.NameEn,
                ValidFrom = seed.ValidFrom,
                ValidTo = seed.ValidTo,
                Source = Source,
            });
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
