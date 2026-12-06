// <copyright file="GrIrClosingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses of a GR/IR period closing and of its accrual reversal.
/// </summary>
public static class GrIrClosingStatuses
{
    /// <summary>
    /// The closing accrued the goods received not invoiced.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The accrual of the closing was reversed.
    /// </summary>
    public const string Reversed = "reversed";

    /// <summary>
    /// The closing found nothing to accrue.
    /// </summary>
    public const string NoAccrual = "no_accrual";

    /// <summary>
    /// The reversal waits for its date.
    /// </summary>
    public const string ReversalPending = "pending";

    /// <summary>
    /// The reversal was posted.
    /// </summary>
    public const string ReversalPosted = "posted";

    /// <summary>
    /// There is no accrual, so no reversal is required.
    /// </summary>
    public const string ReversalNotRequired = "not_required";
}
