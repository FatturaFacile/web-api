// <copyright file="GovRiskRating.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The rating of a risk score.</summary>
public static class GovRiskRating
{
    /// <summary>Rating of 1-4.</summary>
    public const string Low = "low";

    /// <summary>Rating of 5-9.</summary>
    public const string Medium = "medium";

    /// <summary>Rating of 10-14.</summary>
    public const string High = "high";

    /// <summary>Rating of 15-25.</summary>
    public const string Critical = "critical";

    /// <summary>Rates a score.</summary>
    /// <param name="score">Likelihood times impact.</param>
    /// <returns>The rating.</returns>
    public static string Of(int score) => score switch
    {
        >= 15 => Critical,
        >= 10 => High,
        >= 5 => Medium,
        _ => Low,
    };
}
