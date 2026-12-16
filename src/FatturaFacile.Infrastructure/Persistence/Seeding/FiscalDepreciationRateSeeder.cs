// <copyright file="FiscalDepreciationRateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AssetManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The official fiscal depreciation tables (Laravel "FiscalDepreciationRateSeeder"): the Swiss AFC/ESTV Merkblatt A 1995 and the
/// Italian D.M. 31/12/1988 rates, with the names in five locales, as global rows. A row that exists is refreshed, so a new
/// release of the seed file reaches every database; the rates are reference values to be checked against the current law.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class FiscalDepreciationRateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the rates.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.fiscal-depreciation-rates.json";

    /// <inheritdoc/>
    public int Order => 81;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FiscalDepreciationRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var seed in SeedData.Read<List<FiscalDepreciationRateSeed>>(Resource))
        {
            var row = existing.Find(r => string.Equals(r.Jurisdiction, seed.Jurisdiction, StringComparison.Ordinal)
                && string.Equals(r.SectorCode, seed.SectorCode, StringComparison.Ordinal)
                && string.Equals(r.CategoryCode, seed.CategoryCode, StringComparison.Ordinal));
            if (row is null)
            {
                row = new FiscalDepreciationRate { Jurisdiction = seed.Jurisdiction, SectorCode = seed.SectorCode, CategoryCode = seed.CategoryCode };
                _ = context.Set<FiscalDepreciationRate>().Add(row);
            }

            row.RegimeCode = seed.RegimeCode;
            row.SectorName = seed.SectorName;
            row.CategoryName = seed.CategoryName;
            row.DecliningRatePercent = Number(seed.DecliningRatePercent);
            row.LinearRatePercent = Number(seed.LinearRatePercent);
            row.FirstYearHalfRate = seed.FirstYearHalfRate;
            row.ImmediateExpensingAllowed = seed.ImmediateExpensingAllowed;
            row.ImmediateExpensingThreshold = Number(seed.ImmediateExpensingThreshold);
            row.LegalReference = seed.LegalReference;
            row.TranslationsJson = seed.Translations.GetRawText();
            row.IsActive = true;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static decimal? Number(string? value) =>
        value is null ? null : decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture);
}
