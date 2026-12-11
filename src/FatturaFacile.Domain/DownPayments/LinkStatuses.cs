// <copyright file="LinkStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The state of a link of the chain.
/// </summary>
public static class LinkStatuses
{
    /// <summary>Open.</summary>
    public const string Open = "open";

    /// <summary>Issued.</summary>
    public const string Issued = "issued";

    /// <summary>Partly credited.</summary>
    public const string PartiallyCredited = "partially_credited";

    /// <summary>Fully credited.</summary>
    public const string Credited = "credited";

    /// <summary>Settled.</summary>
    public const string Settled = "settled";

    /// <summary>Converted.</summary>
    public const string Converted = "converted";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Issued, PartiallyCredited, Credited, Settled, Converted, Cancelled];
}
