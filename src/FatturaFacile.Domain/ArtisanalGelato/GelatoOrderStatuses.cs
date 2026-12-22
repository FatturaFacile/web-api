// <copyright file="GelatoOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Lifecycle statuses and allowed transitions of a gelato pre-order.
/// </summary>
public static class GelatoOrderStatuses
{
    /// <summary>Initial pre-order state.</summary>
    public const string PreOrder = "pre_order";

    /// <summary>Confirmed by the laboratory/shop.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>Ready for customer pickup.</summary>
    public const string Ready = "ready";

    /// <summary>Collected by the customer.</summary>
    public const string Collected = "collected";

    /// <summary>Cancelled before collection.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets all statuses accepted by the status update endpoint.</summary>
    public static IReadOnlyList<string> TransitionTargets { get; } = [Confirmed, Ready, Collected, Cancelled];

    /// <summary>Determines whether transitioning from <paramref name="current"/> to <paramref name="next"/> is allowed.</summary>
    /// <param name="current">The current status.</param>
    /// <param name="next">The target status.</param>
    /// <returns><see langword="true"/> if allowed; otherwise <see langword="false"/>.</returns>
    public static bool CanTransition(string current, string next) => current switch
    {
        PreOrder => string.Equals(next, Confirmed, StringComparison.Ordinal) || string.Equals(next, Cancelled, StringComparison.Ordinal),
        Confirmed => string.Equals(next, Ready, StringComparison.Ordinal) || string.Equals(next, Cancelled, StringComparison.Ordinal),
        Ready => string.Equals(next, Collected, StringComparison.Ordinal) || string.Equals(next, Cancelled, StringComparison.Ordinal),
        _ => false,
    };
}
