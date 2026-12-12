// <copyright file="WmsScanConflictPolicies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// What the server does with an offline scan event the rules refused (Laravel "ConflictPolicy").
/// </summary>
public static class WmsScanConflictPolicies
{
    /// <summary>The event stays a conflict for a supervisor (the default).</summary>
    public const string Manual = "manual";

    /// <summary>The server state stands and the offline event is dropped.</summary>
    public const string ServerWins = "server_wins";

    /// <summary>The newer write, by the client timestamp, stands.</summary>
    public const string LastWriteWins = "last_write_wins";

    /// <summary>A count event is applied again as an addition to the current count.</summary>
    public const string MergeQuantities = "merge_quantities";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual, ServerWins, LastWriteWins, MergeQuantities];
}
