// <copyright file="ClmRadarBuckets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The buckets of the cancellation notice radar.
/// </summary>
public static class ClmRadarBuckets
{
    /// <summary>The value "critical_30": the notice deadline is within 30 days.</summary>
    public const string Critical30 = "critical_30";

    /// <summary>The value "warning_60": the notice deadline is within 60 days.</summary>
    public const string Warning60 = "warning_60";

    /// <summary>The value "watch_90": the notice deadline is within 90 days.</summary>
    public const string Watch90 = "watch_90";

    /// <summary>The value "overdue_or_auto_renewed": the notice deadline has passed.</summary>
    public const string Overdue = "overdue_or_auto_renewed";

    /// <summary>The value "safe": the notice deadline is more than 90 days away.</summary>
    public const string Safe = "safe";

    /// <summary>Gets every bucket a client can filter by.</summary>
    public static IReadOnlyList<string> All { get; } = [Critical30, Warning60, Watch90, Overdue, Safe];
}
