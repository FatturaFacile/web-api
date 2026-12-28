// <copyright file="PosSyncStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of one queued item.</summary>
public static class PosSyncStatuses
{
    /// <summary>Stored.</summary>
    public const string Synced = "synced";

    /// <summary>Stored before.</summary>
    public const string AlreadySynced = "already_synced";

    /// <summary>Stored, with something for a manager to look at.</summary>
    public const string Conflict = "conflict";

    /// <summary>Refused.</summary>
    public const string Failed = "failed";
}
