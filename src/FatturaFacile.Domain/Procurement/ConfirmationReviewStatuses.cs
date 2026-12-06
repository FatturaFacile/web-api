// <copyright file="ConfirmationReviewStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The review state of a supplier order confirmation (Laravel "ConfirmationReviewStatus"): a confirmation within the
/// tolerance is accepted automatically, one beyond it waits for a buyer and reaches the order only once approved.
/// </summary>
public static class ConfirmationReviewStatuses
{
    /// <summary>
    /// The confirmation waits for a buyer.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// A buyer approved the confirmation.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// A buyer refused the confirmation, or a newer one replaced it.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The confirmation was within the tolerance and applied at once.
    /// </summary>
    public const string AutoAccepted = "auto_accepted";
}
