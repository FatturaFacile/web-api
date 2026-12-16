// <copyright file="FxEntryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of a generated accounting entry (Laravel "EntryStatus").</summary>
public static class FxEntryStatuses
{
    /// <summary>Proposed, not posted to the ledger yet.</summary>
    public const string Proposed = "proposed";

    /// <summary>Posted to the ledger.</summary>
    public const string Posted = "posted";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Proposed, Posted];
}
