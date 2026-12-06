// <copyright file="BlanketAgreementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a blanket agreement ("blanket_agreements.status") and the moves of its life cycle (Laravel
/// "BlanketAgreementService").
/// </summary>
public static class BlanketAgreementStatuses
{
    /// <summary>
    /// The agreement is being prepared: it can be edited but takes no call-off.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The agreement is in force and takes call-off orders inside its validity period.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// The agreement takes no call-off until it is activated again.
    /// </summary>
    public const string Suspended = "suspended";

    /// <summary>
    /// The whole committed balance was called off.
    /// </summary>
    public const string Exhausted = "exhausted";

    /// <summary>
    /// The validity period is over.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// The agreement was closed for good.
    /// </summary>
    public const string Closed = "closed";

    private static readonly Dictionary<string, string[]> Moves = new(StringComparer.Ordinal)
    {
        [Active] = [Draft, Suspended],
        [Suspended] = [Active],
        [Closed] = [Draft, Active, Suspended, Exhausted, Expired],
    };

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Suspended, Exhausted, Expired, Closed];

    /// <summary>
    /// Determines whether the agreement can be moved to a target status by its life cycle.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status ("active", "suspended" or "closed").</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public static bool CanMove(string from, string to) =>
        Moves.TryGetValue(to, out var sources) && sources.Contains(from, StringComparer.Ordinal);
}
