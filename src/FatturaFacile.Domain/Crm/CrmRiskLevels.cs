// <copyright file="CrmRiskLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The churn risk levels.</summary>
public static class CrmRiskLevels
{
    /// <summary>The "low" value.</summary>
    public const string Low = "low";

    /// <summary>The "medium" value.</summary>
    public const string Medium = "medium";

    /// <summary>The "high" value.</summary>
    public const string High = "high";

    /// <summary>The "critical" value.</summary>
    public const string Critical = "critical";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Critical];
}
