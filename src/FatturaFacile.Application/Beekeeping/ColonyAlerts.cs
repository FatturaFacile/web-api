// <copyright file="ColonyAlerts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Automated colony alerts: swarming risk, queenlessness, weak colony and old queen.
/// The codes map to the frontend keys "beekeeping.alert.&lt;code&gt;".
/// </summary>
public static class ColonyAlerts
{
    /// <summary>The colony is at risk of swarming.</summary>
    public const string SwarmingRisk = "swarming_risk";

    /// <summary>The colony has no queen.</summary>
    public const string Queenless = "queenless";

    /// <summary>The colony is weak.</summary>
    public const string WeakColony = "weak_colony";

    /// <summary>The queen is old.</summary>
    public const string OldQueen = "old_queen";

    /// <summary>Evaluates the alerts of a colony.</summary>
    /// <param name="facts">The colony facts.</param>
    /// <param name="currentYear">The year the queen age is computed in.</param>
    /// <returns>The alert codes.</returns>
    public static IReadOnlyList<string> Evaluate(ColonyFacts facts, int currentYear)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var alerts = new List<string>(4);
        var crowded = facts.BroodFrames >= BeekeepingParameters.SwarmBroodFrames && facts.SupersCount == 0;

        if (facts.SwarmCellsLeft >= BeekeepingParameters.SwarmCellsThreshold || crowded)
        {
            alerts.Add(SwarmingRisk);
        }

        if (string.Equals(facts.QueenStatus, "missing", StringComparison.Ordinal) || facts.NoBroodNorQueen)
        {
            alerts.Add(Queenless);
        }

        if (facts.StrengthScore <= BeekeepingParameters.WeakStrengthScore)
        {
            alerts.Add(WeakColony);
        }

        if (facts.QueenYear is { } year && currentYear - year >= BeekeepingParameters.OldQueenYears)
        {
            alerts.Add(OldQueen);
        }

        return alerts;
    }
}
