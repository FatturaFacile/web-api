// <copyright file="RebateContributionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The statuses of a contribution.
/// </summary>
public static class RebateContributionStatuses
{
    /// <summary>Planned on a due date, still editable.</summary>
    public const string Planned = "planned";

    /// <summary>Booked by an accrual.</summary>
    public const string Accrued = "accrued";

    /// <summary>Settled with the supplier.</summary>
    public const string Settled = "settled";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Accrued, Settled, Cancelled];
}
