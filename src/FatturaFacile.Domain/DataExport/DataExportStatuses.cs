// <copyright file="DataExportStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DataExport;

/// <summary>The states of an export.</summary>
public static class DataExportStatuses
{
    /// <summary>Waiting to run.</summary>
    public const string Queued = "queued";

    /// <summary>Being built.</summary>
    public const string Running = "running";

    /// <summary>The file is ready.</summary>
    public const string Completed = "completed";

    /// <summary>The export failed.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Running, Completed, Failed];
}
