// <copyright file="TransferPricingReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared reference corridors of the transfer pricing module (Laravel "TransferPricingReferenceDataSeeder"), idempotent: indicative
/// interquartile ranges that a group must replace with its own benchmark study before using them as documentation.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class TransferPricingReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    private static readonly int[] Years = [2025, 2026, 2027];

    private static readonly string[] Axes = ["CH_IT", "IT_CH"];

    /// <summary>The studies, in percent; the Berry ratio is a ratio.</summary>
    private static readonly (string Category, string Method, string Indicator, int Sample, decimal Min, decimal Q1, decimal Median, decimal Q3, decimal Max)[] Studies =
    [
        ("MANAGEMENT_FEES", "COST_PLUS", "NET_COST_PLUS", 38, 1.50m, 4.00m, 5.00m, 7.00m, 11.00m),
        ("MANAGEMENT_FEES", "TNMM", "ROS", 38, 1.40m, 3.80m, 4.80m, 6.50m, 9.90m),
        ("MANAGEMENT_FEES", "TNMM", "BERRY_RATIO", 38, 1.02m, 1.04m, 1.05m, 1.07m, 1.11m),
        ("IT", "COST_PLUS", "NET_COST_PLUS", 42, 2.00m, 5.00m, 6.50m, 8.50m, 13.00m),
        ("IT", "TNMM", "ROS", 42, 1.90m, 4.70m, 6.10m, 7.80m, 11.50m),
        ("IT", "TNMM", "BERRY_RATIO", 42, 1.02m, 1.05m, 1.07m, 1.09m, 1.14m),
        ("HR", "COST_PLUS", "NET_COST_PLUS", 31, 1.50m, 4.50m, 5.50m, 7.50m, 10.50m),
        ("HR", "TNMM", "ROS", 31, 1.40m, 4.30m, 5.20m, 7.00m, 9.50m),
        ("R_AND_D", "COST_PLUS", "NET_COST_PLUS", 27, 4.00m, 7.00m, 9.00m, 12.00m, 18.00m),
        ("R_AND_D", "TNMM", "ROS", 27, 3.80m, 6.50m, 8.30m, 10.70m, 15.30m),
        ("LOGISTICS", "COST_PLUS", "NET_COST_PLUS", 24, 2.50m, 5.00m, 7.00m, 9.50m, 14.00m),
        ("LOGISTICS", "TNMM", "ROS", 24, 2.40m, 4.70m, 6.50m, 8.60m, 12.30m),
        ("COMMERCIAL", "RESALE_MINUS", "ROS", 36, 0.80m, 2.00m, 3.50m, 5.50m, 9.00m),
        ("COMMERCIAL", "TNMM", "ROCE", 36, 3.00m, 7.00m, 11.00m, 16.00m, 25.00m),
        ("ROYALTIES", "CUP", "ROS", 18, 1.00m, 3.00m, 5.00m, 8.00m, 12.00m),
    ];

    /// <inheritdoc/>
    public int Order => 87;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var rows = await context.Set<BenchmarkCorridor>()
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var existing = rows.ToDictionary(c => Key(c.FiscalYear, c.JurisdictionAxis, c.ServiceCategory, c.TpMethod, c.ProfitLevelIndicator), StringComparer.Ordinal);

        foreach (var year in Years)
        {
            foreach (var axis in Axes)
            {
                foreach (var (category, method, indicator, sample, min, q1, median, q3, max) in Studies)
                {
                    if (!existing.TryGetValue(Key(year, axis, category, method, indicator), out var corridor))
                    {
                        corridor = new BenchmarkCorridor
                        {
                            FiscalYear = year,
                            JurisdictionAxis = axis,
                            ServiceCategory = category,
                            TpMethod = method,
                            ProfitLevelIndicator = indicator,
                        };
                        corridor.AssignTenant(tenantId: null);
                        _ = context.Set<BenchmarkCorridor>().Add(corridor);
                    }

                    corridor.StudyReference = string.Create(CultureInfo.InvariantCulture, $"Indicative reference corridor {year} ({axis}, {category})");
                    corridor.SampleSize = sample;
                    corridor.MinValue = min;
                    corridor.Q1Value = q1;
                    corridor.MedianValue = median;
                    corridor.Q3Value = q3;
                    corridor.MaxValue = max;
                    corridor.Notes = "Indicative value: replace with the benchmark study of the group (comparables search) before using it as documentation.";
                    corridor.IsActive = true;
                }
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string Key(int year, string axis, string category, string method, string indicator) =>
        string.Create(CultureInfo.InvariantCulture, $"{year}|{axis}|{category}|{method}|{indicator}");
}
