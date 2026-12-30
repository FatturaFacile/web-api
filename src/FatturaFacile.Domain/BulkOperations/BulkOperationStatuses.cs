// <copyright file="BulkOperationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>The states of a bulk operation.</summary>
public static class BulkOperationStatuses
{
    /// <summary>Not started.</summary>
    public const string Pending = "pending";

    /// <summary>A full dry-run is running.</summary>
    public const string Validating = "validating";

    /// <summary>Running.</summary>
    public const string Processing = "processing";

    /// <summary>Done.</summary>
    public const string Completed = "completed";

    /// <summary>Failed.</summary>
    public const string Failed = "failed";

    /// <summary>Undone.</summary>
    public const string RolledBack = "rolled_back";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Validating, Processing, Completed, Failed, RolledBack];
}
