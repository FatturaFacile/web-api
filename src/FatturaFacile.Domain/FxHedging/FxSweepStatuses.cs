// <copyright file="FxSweepStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of a daily sweep (Laravel "SweepStatus").</summary>
public static class FxSweepStatuses
{
    /// <summary>The sweep was only simulated; nothing moved.</summary>
    public const string Simulated = "simulated";

    /// <summary>The sweep was executed.</summary>
    public const string Executed = "executed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Simulated, Executed];
}
