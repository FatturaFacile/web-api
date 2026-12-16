// <copyright file="DunningInterestRateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global late-payment interest rate periods of the dunning module (Laravel "DebtCollectionReferenceSeeder"), idempotent: the Swiss
/// statutory 5% (Art. 104 CO) and, for Italy, the ECB main refinancing rate of the first day of each semester plus the 8 points of
/// D.Lgs. 231/2002. The last period stays open until a newer notice is entered, so the rate of the current semester must be confirmed
/// against the notice of the Ministry of Economy and Finance every January and July. A company overrides them with rows of its own.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class DunningInterestRateSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const decimal ItalianMarkup = 8m;

    private static readonly (string From, decimal Rate)[] EcbReferenceRates =
    [
        ("2013-01-01", 0.75m), ("2013-07-01", 0.50m), ("2014-01-01", 0.25m), ("2014-07-01", 0.15m),
        ("2015-01-01", 0.05m), ("2015-07-01", 0.05m), ("2016-01-01", 0m), ("2016-07-01", 0m),
        ("2017-01-01", 0m), ("2017-07-01", 0m), ("2018-01-01", 0m), ("2018-07-01", 0m),
        ("2019-01-01", 0m), ("2019-07-01", 0m), ("2020-01-01", 0m), ("2020-07-01", 0m),
        ("2021-01-01", 0m), ("2021-07-01", 0m), ("2022-01-01", 0m), ("2022-07-01", 0m),
        ("2023-01-01", 2.50m), ("2023-07-01", 4.00m), ("2024-01-01", 4.50m), ("2024-07-01", 4.25m),
        ("2025-01-01", 3.15m), ("2025-07-01", 2.15m), ("2026-01-01", 2.15m),
    ];

    /// <inheritdoc/>
    public int Order => 78;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<DunningInterestRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        Upsert(existing, new RateRow(DebtJurisdictions.Switzerland, InterestKinds.StatutoryCh, new DateOnly(1912, 1, 1), 5m, 0m, To: null, "Art. 104 CO"));
        for (var index = 0; index < EcbReferenceRates.Length; index++)
        {
            var from = DateOnly.ParseExact(EcbReferenceRates[index].From, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateOnly? to = index + 1 < EcbReferenceRates.Length
                ? DateOnly.ParseExact(EcbReferenceRates[index + 1].From, "yyyy-MM-dd", CultureInfo.InvariantCulture).AddDays(-1)
                : null;
            Upsert(existing, new RateRow(DebtJurisdictions.Italy, InterestKinds.EcbIt, from, EcbReferenceRates[index].Rate, ItalianMarkup, to, "D.Lgs. 231/2002"));
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private void Upsert(List<DunningInterestRate> existing, RateRow row)
    {
        var rate = existing.Find(r => string.Equals(r.Jurisdiction, row.Jurisdiction, StringComparison.Ordinal) && string.Equals(r.Kind, row.Kind, StringComparison.Ordinal) && r.EffectiveFrom == row.From);
        if (rate is null)
        {
            rate = new DunningInterestRate { Jurisdiction = row.Jurisdiction, Kind = row.Kind, EffectiveFrom = row.From };
            _ = context.Set<DunningInterestRate>().Add(rate);
        }

        rate.BaseRatePercent = row.BaseRate;
        rate.MarkupPercent = row.Markup;
        rate.EffectiveTo = row.To;
        rate.Notes = row.Notes;
    }

    private sealed record RateRow(string Jurisdiction, string Kind, DateOnly From, decimal BaseRate, decimal Markup, DateOnly? To, string Notes);
}
