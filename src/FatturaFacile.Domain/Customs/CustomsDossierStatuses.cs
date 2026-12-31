// <copyright file="CustomsDossierStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of a forwarding dossier.</summary>
public static class CustomsDossierStatuses
{
    /// <summary>Just opened.</summary>
    public const string Open = "open";

    /// <summary>A quote was made.</summary>
    public const string Quoted = "quoted";

    /// <summary>The goods are travelling.</summary>
    public const string InTransit = "in_transit";

    /// <summary>Every package was delivered.</summary>
    public const string Delivered = "delivered";

    /// <summary>The revenue was billed.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>Closed.</summary>
    public const string Closed = "closed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Quoted, InTransit, Delivered, Invoiced, Closed, Cancelled];
}
