// <copyright file="ScorecardDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The default scorecard of a company (Laravel "CreditScoringService::DefaultFactors" and "DefaultBands").</summary>
public static class ScorecardDefaults
{
    /// <summary>Gets the default factors in calculation order; the weights add up to 100.</summary>
    public static IReadOnlyList<(string Code, string Name, string Source, decimal Weight)> Factors { get; } =
    [
        ("overdue_ratio", "Share of the exposure overdue", ScorecardFactorSources.OverdueRatio, 30m),
        ("max_days_overdue", "Days overdue of the oldest invoice", ScorecardFactorSources.MaxDaysOverdue, 30m),
        ("limit_utilisation", "Use of the credit limit", ScorecardFactorSources.LimitUtilisation, 20m),
        ("relationship_months", "Months of relationship", ScorecardFactorSources.RelationshipMonths, 10m),
        ("analyst_opinion", "Analyst opinion", ScorecardFactorSources.Manual, 10m),
    ];

    /// <summary>Gets the default rating bands, from A (best) to E.</summary>
    public static IReadOnlyList<(string Code, string Name, decimal Min, decimal Max, string Risk, decimal Multiplier, decimal Ceiling)> Bands { get; } =
    [
        ("A", "Excellent", 85m, 100m, CreditRiskLevels.Low, 1.50m, 250_000m),
        ("B", "Good", 70m, 84.99m, CreditRiskLevels.Low, 1.00m, 100_000m),
        ("C", "Fair", 50m, 69.99m, CreditRiskLevels.Medium, 0.60m, 30_000m),
        ("D", "Weak", 30m, 49.99m, CreditRiskLevels.High, 0.25m, 5_000m),
        ("E", "Critical", 0m, 29.99m, CreditRiskLevels.Critical, 0m, 0m),
    ];
}
