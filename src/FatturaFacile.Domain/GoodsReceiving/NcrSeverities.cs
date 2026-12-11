// <copyright file="NcrSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The severity of a supplier-defect Non-Conformity Report.
/// </summary>
public static class NcrSeverities
{
    /// <summary>A minor defect.</summary>
    public const string Minor = "minor";

    /// <summary>A major defect.</summary>
    public const string Major = "major";

    /// <summary>A critical defect.</summary>
    public const string Critical = "critical";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Minor, Major, Critical];
}
