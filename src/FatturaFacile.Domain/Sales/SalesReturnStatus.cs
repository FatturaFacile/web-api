// <copyright file="SalesReturnStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a <see cref="SalesReturn"/> and the moves between them:
/// requested to approved, rejected or cancelled; approved to received or cancelled; received to credited.
/// </summary>
public static class SalesReturnStatus
{
    /// <summary>
    /// The return was asked for and waits for an authorisation.
    /// </summary>
    public const string Requested = "requested";

    /// <summary>
    /// A sales manager authorised the return.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The warehouse received the goods.
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// A credit note was issued for the return (final).
    /// </summary>
    public const string Credited = "credited";

    /// <summary>
    /// The return was refused (final).
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The return was cancelled before it was received (final).
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// Gets the state machine of the returns.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Requested] = [Approved, Rejected, Cancelled],
        [Approved] = [Received, Cancelled],
        [Received] = [Credited],
        [Credited] = [],
        [Rejected] = [],
        [Cancelled] = [],
    });

    /// <summary>
    /// Gets the statuses whose quantities count against what can still be returned.
    /// </summary>
    public static IReadOnlyList<string> Active { get; } = [Requested, Approved, Received, Credited];
}
