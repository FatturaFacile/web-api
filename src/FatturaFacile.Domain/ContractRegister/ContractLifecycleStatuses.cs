// <copyright file="ContractLifecycleStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The lifecycle of a contract of the register (Laravel "ContractStatus"): draft, review, active, renewal, expired and terminated,
/// with the moves allowed from each state.
/// </summary>
public static class ContractLifecycleStatuses
{
    /// <summary>A contract being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>A contract under review or approval.</summary>
    public const string Review = "review";

    /// <summary>A contract in force.</summary>
    public const string Active = "active";

    /// <summary>A contract in force whose renewal is being negotiated.</summary>
    public const string Renewal = "renewal";

    /// <summary>A contract past its end date.</summary>
    public const string Expired = "expired";

    /// <summary>A contract ended before its end date (final).</summary>
    public const string Terminated = "terminated";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Review, Active, Renewal, Expired, Terminated];

    /// <summary>Maps a stored status to the lifecycle one: "pending_approval" is a review and "cancelled" is terminated.</summary>
    /// <param name="stored">The status as stored.</param>
    /// <returns>The lifecycle status, or null when the stored status is outside the lifecycle.</returns>
    public static string? FromStored(string? stored) => stored switch
    {
        "pending_approval" => Review,
        "cancelled" => Terminated,
        _ => All.Contains(stored, StringComparer.Ordinal) ? stored : null,
    };

    /// <summary>Gets the states a contract can move to from a state.</summary>
    /// <param name="status">The lifecycle status.</param>
    /// <returns>The allowed next states, empty for a terminated contract or an unknown status.</returns>
    public static IReadOnlyList<string> Next(string? status) => status switch
    {
        Draft => [Review, Active],
        Review => [Draft, Active],
        Active => [Renewal, Expired, Terminated],
        Renewal => [Active, Expired, Terminated],
        Expired => [Renewal, Active],
        _ => [],
    };

    /// <summary>Determines whether a contract in this state is in force.</summary>
    /// <param name="status">The lifecycle status.</param>
    /// <returns><see langword="true"/> for an active contract or one in renewal.</returns>
    public static bool IsInForce(string? status) =>
        string.Equals(status, Active, StringComparison.Ordinal) || string.Equals(status, Renewal, StringComparison.Ordinal);
}
