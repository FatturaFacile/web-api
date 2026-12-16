// <copyright file="ExchangeRateSyncStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>The life of a run of a rate provider.</summary>
public static class ExchangeRateSyncStatuses
{
    /// <summary>Waiting to start.</summary>
    public const string Queued = "queued";

    /// <summary>Reading the feed.</summary>
    public const string Running = "running";

    /// <summary>The rates were stored.</summary>
    public const string Succeeded = "succeeded";

    /// <summary>The feed failed; no rate was stored.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Running, Succeeded, Failed];
}
