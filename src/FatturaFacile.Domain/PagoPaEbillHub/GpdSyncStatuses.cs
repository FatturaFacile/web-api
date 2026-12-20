// <copyright file="GpdSyncStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Where a debt position stands with the Gestione Posizioni Debitorie (GPD) of PagoPA.</summary>
public static class GpdSyncStatuses
{
    /// <summary>Created here and not sent.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting to be accepted by GPD.</summary>
    public const string PendingPublish = "pending_publish";

    /// <summary>Published: the debtor can pay it.</summary>
    public const string Published = "published";

    /// <summary>Published and changed afterwards.</summary>
    public const string Updated = "updated";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Not payable any more.</summary>
    public const string Expired = "expired";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingPublish, Published, Updated, Cancelled, Expired];

    /// <summary>Determines whether a position in this state can still be sent to GPD.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a draft or a position waiting to be accepted.</returns>
    public static bool CanPublish(string status) =>
        string.Equals(status, Draft, StringComparison.Ordinal) || string.Equals(status, PendingPublish, StringComparison.Ordinal);
}
