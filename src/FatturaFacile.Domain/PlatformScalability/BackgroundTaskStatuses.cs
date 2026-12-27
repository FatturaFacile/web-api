// <copyright file="BackgroundTaskStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PlatformScalability;

/// <summary>Lifecycle of a background task (the labels are the PLATFORM_SCALE.STATUS.* translations).</summary>
public static class BackgroundTaskStatuses
{
    /// <summary>Waiting for a worker.</summary>
    public const string Pending = "pending";

    /// <summary>Being executed.</summary>
    public const string Processing = "processing";

    /// <summary>Finished successfully.</summary>
    public const string Completed = "completed";

    /// <summary>Finished with an error.</summary>
    public const string Failed = "failed";

    /// <summary>Stopped on request.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Whether a status never changes again.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for completed, failed and cancelled.</returns>
    public static bool IsFinal(string status) => string.Equals(status, Completed, StringComparison.Ordinal)
        || string.Equals(status, Failed, StringComparison.Ordinal)
        || string.Equals(status, Cancelled, StringComparison.Ordinal);
}
