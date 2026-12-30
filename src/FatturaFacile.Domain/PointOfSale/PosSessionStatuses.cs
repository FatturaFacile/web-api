// <copyright file="PosSessionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Life cycle of a cashier shift: open, closing control, closed, posted to the general ledger.</summary>
public static class PosSessionStatuses
{
    /// <summary>Selling.</summary>
    public const string Open = "open";

    /// <summary>Blind count in progress.</summary>
    public const string ClosingControl = "closing_control";

    /// <summary>Closed.</summary>
    public const string Closed = "closed";

    /// <summary>Closed and posted.</summary>
    public const string PostedToGl = "posted_to_gl";

    /// <summary>Tells whether a shift in this status still holds its till.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for open and closing control.</returns>
    public static bool HoldsTerminal(string status) => string.Equals(status, Open, StringComparison.Ordinal) || string.Equals(status, ClosingControl, StringComparison.Ordinal);

    /// <summary>Tells whether the drawer totals may be shown.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True once the shift is closed.</returns>
    public static bool IsFinal(string status) => string.Equals(status, Closed, StringComparison.Ordinal) || string.Equals(status, PostedToGl, StringComparison.Ordinal);
}
