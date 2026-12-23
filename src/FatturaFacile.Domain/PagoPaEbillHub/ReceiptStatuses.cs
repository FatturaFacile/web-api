// <copyright file="ReceiptStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Where a telematic receipt (RT) stands.</summary>
public static class ReceiptStatuses
{
    /// <summary>Received and not applied.</summary>
    public const string Pending = "pending";

    /// <summary>Applied to a debt position, waiting for the flow of the settlement.</summary>
    public const string Matched = "matched";

    /// <summary>No debt position of the creditor carries its payment identifier.</summary>
    public const string Unmatched = "unmatched";

    /// <summary>Applied, and the flow of the settlement that carries it is closed.</summary>
    public const string Reconciled = "reconciled";

    /// <summary>The amount is not the one owed, or the debt position takes no more money: to be reviewed.</summary>
    public const string Discrepancy = "discrepancy";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Matched, Unmatched, Discrepancy, Reconciled];
}
