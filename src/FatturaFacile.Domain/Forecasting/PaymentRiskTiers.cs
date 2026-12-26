// <copyright file="PaymentRiskTiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Forecasting;

/// <summary>The collection risk tiers of a customer and how they are derived from the recency-weighted payment delay.</summary>
public static class PaymentRiskTiers
{
    /// <summary>The low tier.</summary>
    public const string Low = "low";

    /// <summary>The moderate tier.</summary>
    public const string Moderate = "moderate";

    /// <summary>The high tier.</summary>
    public const string High = "high";

    /// <summary>The critical tier.</summary>
    public const string Critical = "critical";

    /// <summary>Classifies a customer from the expected delay and the probability of paying on time.</summary>
    /// <param name="expectedDaysLate">The expected days after the due date.</param>
    /// <param name="onTimeProbability">The probability of paying on time, from 0 to 1.</param>
    /// <returns>The tier.</returns>
    public static string Classify(decimal expectedDaysLate, decimal onTimeProbability) => expectedDaysLate switch
    {
        > 40m => Critical,
        > 20m => High,
        > 5m => Moderate,
        > 2m when onTimeProbability < 0.15m => Moderate,
        _ => Low,
    };

    /// <summary>Gets the ordering weight of a tier, from 0 (low) to 3 (critical).</summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The weight.</returns>
    public static int Severity(string? tier) => tier switch
    {
        Critical => 3,
        High => 2,
        Moderate => 1,
        _ => 0,
    };
}
