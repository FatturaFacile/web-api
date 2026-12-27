// <copyright file="AccessAnomalies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The anomalies the threat detection flags.</summary>
public static class AccessAnomalies
{
    /// <summary>The "BruteForce" value.</summary>
    public const string BruteForce = "BruteForce";

    /// <summary>The "ImpossibleTravel" value.</summary>
    public const string ImpossibleTravel = "ImpossibleTravel";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [BruteForce, ImpossibleTravel];
}
