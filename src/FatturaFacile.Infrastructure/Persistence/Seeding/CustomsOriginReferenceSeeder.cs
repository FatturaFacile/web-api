// <copyright file="CustomsOriginReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the free trade agreements with their origin declaration texts and an initial set of tariff codes (Laravel
/// "CustomsAndPemOriginSeeder"), shared by every tenant. Only codes that never existed are added, so edited and deleted rows
/// are left alone.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="timeProvider">The clock that stamps the import time.</param>
public sealed class CustomsOriginReferenceSeeder(ApplicationDbContext context, TimeProvider timeProvider) : IDataSeeder
{
    /// <summary>The embedded resource of the agreements and tariff codes.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.customs-origin-reference.json";

    /// <summary>The source recorded on the seeded tariff codes.</summary>
    public const string Source = "seed";

    /// <inheritdoc/>
    public int Order => 90;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var file = SeedData.Read<CustomsOriginSeedFile>(Resource);
        await SeedAgreementsAsync(file.Agreements, cancellationToken).ConfigureAwait(false);
        await SeedTaricCodesAsync(file.TaricCodes, cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static FreeTradeAgreement Agreement(TradeAgreementSeed seed)
    {
        var agreement = new FreeTradeAgreement(seed.Code);
        agreement.Rename(seed.Name);
        agreement.SetPartnerCountries(seed.PartnerCountries);
        agreement.SetThresholds(seed.ValueThresholdEur, seed.ValueThresholdChf);
        agreement.SetProofTypes(seed.ProofTypes);
        agreement.SetExporterSupport(seed.SupportsApprovedExporter, seed.SupportsRex);
        agreement.SetDeclarationTemplates(seed.DeclarationTemplates);
        agreement.SetDeclarationTemplatesNoAuth(seed.DeclarationTemplatesNoAuth);
        agreement.SetNotes(seed.Notes);
        agreement.SetActive(seed.IsActive);
        return agreement;
    }

    private async Task SeedAgreementsAsync(IReadOnlyList<TradeAgreementSeed> seeds, CancellationToken cancellationToken)
    {
        var codes = await context.Set<FreeTradeAgreement>()
            .IgnoreQueryFilters()
            .Select(a => a.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var existing = codes.ToHashSet(StringComparer.Ordinal);

        foreach (var seed in seeds.Where(s => !existing.Contains(s.Code)))
        {
            _ = context.Set<FreeTradeAgreement>().Add(Agreement(seed));
        }
    }

    private async Task SeedTaricCodesAsync(IReadOnlyList<TaricCodeSeed> seeds, CancellationToken cancellationToken)
    {
        var codes = await context.Set<CustomsTaricCode>()
            .IgnoreQueryFilters()
            .Select(c => c.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var existing = codes.ToHashSet(StringComparer.Ordinal);
        var importedAt = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var seed in seeds.Where(s => !existing.Contains(s.Code)))
        {
            var code = new CustomsTaricCode(seed.Code);
            code.Describe(seed.Description);
            code.SetSupplementaryUnit(seed.SupplementaryUnit);
            code.SetDutyRateNotes(seed.DutyRateNotes);
            code.SetDutyRatePercent(seed.DutyRatePercent is null ? null : decimal.Parse(seed.DutyRatePercent, NumberStyles.Number, CultureInfo.InvariantCulture));
            code.SetMeasures(seed.Measures);
            code.MarkImported(Source, importedAt);
            _ = context.Set<CustomsTaricCode>().Add(code);
        }
    }
}
