// <copyright file="OvertimeBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The periods an overtime threshold is measured over.</summary>
public static class OvertimeBases
{
    /// <summary>The minutes worked in one day.</summary>
    public const string Daily = "daily";

    /// <summary>The minutes worked in one ISO week, less the daily overtime already counted.</summary>
    public const string Weekly = "weekly";

    /// <summary>Gets every basis.</summary>
    public static IReadOnlyList<string> All { get; } = [Daily, Weekly];
}
