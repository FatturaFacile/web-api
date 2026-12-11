// <copyright file="RebateAgreementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The statuses of a rebate agreement.
/// </summary>
public static class RebateAgreementStatuses
{
    /// <summary>Freely editable, not accruing yet.</summary>
    public const string Draft = "draft";

    /// <summary>Locked structure, accruals can be calculated.</summary>
    public const string Active = "active";

    /// <summary>No further accruals; open ones can still be settled.</summary>
    public const string Closed = "closed";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Closed, Cancelled];
}
