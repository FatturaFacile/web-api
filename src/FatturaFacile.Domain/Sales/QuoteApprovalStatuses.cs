// <copyright file="QuoteApprovalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a <see cref="QuoteApprovalRequest"/>.
/// </summary>
public static class QuoteApprovalStatuses
{
    /// <summary>
    /// The level waits for a decision.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The level approved the quote.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The quote was rejected.
    /// </summary>
    public const string Rejected = "rejected";
}
