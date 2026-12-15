// <copyright file="CreditRiskLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The risk levels of a rating band (Laravel "CreditRatingBand::RiskLevels").</summary>
public static class CreditRiskLevels
{
    /// <summary>Low risk.</summary>
    public const string Low = "low";

    /// <summary>Medium risk.</summary>
    public const string Medium = "medium";

    /// <summary>High risk.</summary>
    public const string High = "high";

    /// <summary>Critical risk.</summary>
    public const string Critical = "critical";

    /// <summary>Gets every level.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Critical];
}
