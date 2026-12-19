// <copyright file="ScorecardRecommendations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The recommendation of an interviewer.</summary>
public static class ScorecardRecommendations
{
    /// <summary>A strong yes.</summary>
    public const string StrongHire = "strong_hire";

    /// <summary>A yes.</summary>
    public const string Hire = "hire";

    /// <summary>A no.</summary>
    public const string NoHire = "no_hire";

    /// <summary>Gets every recommendation.</summary>
    public static IReadOnlyList<string> All { get; } = [StrongHire, Hire, NoHire];
}
