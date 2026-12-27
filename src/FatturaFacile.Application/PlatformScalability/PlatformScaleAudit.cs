// <copyright file="PlatformScaleAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The audit ledger entries of the background tasks.</summary>
public static class PlatformScaleAudit
{
    /// <summary>A task was started.</summary>
    public const string Requested = "PLATFORM_TASK_REQUESTED";

    /// <summary>A cancellation was asked.</summary>
    public const string CancelRequested = "PLATFORM_TASK_CANCEL_REQUESTED";

    /// <summary>A task completed.</summary>
    public const string Completed = "PLATFORM_TASK_COMPLETED";

    /// <summary>A task failed.</summary>
    public const string Failed = "PLATFORM_TASK_FAILED";

    /// <summary>A stored file was downloaded.</summary>
    public const string Downloaded = "PLATFORM_TASK_DOWNLOADED";

    /// <summary>Builds an entry.</summary>
    /// <param name="action">The action.</param>
    /// <param name="taskId">The task.</param>
    /// <returns>The entry.</returns>
    public static AppendAuditEntry Entry(string action, Guid taskId) => new("PLATFORM_SCALE", action, "BackgroundTask", taskId.ToString("D"));
}
