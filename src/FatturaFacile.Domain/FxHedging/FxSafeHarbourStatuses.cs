// <copyright file="FxSafeHarbourStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The verdicts of a safe harbour check.</summary>
public static class FxSafeHarbourStatuses
{
    /// <summary>The rate lies inside the safe harbour.</summary>
    public const string Compliant = "compliant";

    /// <summary>The rate lies outside the safe harbour.</summary>
    public const string Breach = "breach";

    /// <summary>The jurisdiction has no safe harbour.</summary>
    public const string NotApplicable = "not_applicable";

    /// <summary>The safe harbour rate of the year is not stored.</summary>
    public const string MissingRate = "missing_rate";

    /// <summary>Gets every verdict.</summary>
    public static IReadOnlyList<string> All { get; } = [Compliant, Breach, NotApplicable, MissingRate];
}
