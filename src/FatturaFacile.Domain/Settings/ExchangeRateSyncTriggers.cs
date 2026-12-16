// <copyright file="ExchangeRateSyncTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>What started a run of a rate provider.</summary>
public static class ExchangeRateSyncTriggers
{
    /// <summary>The schedule of the platform.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The "update now" of a user.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Scheduled, Manual];
}
