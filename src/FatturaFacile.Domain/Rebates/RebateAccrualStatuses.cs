// <copyright file="RebateAccrualStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The statuses of a rebate accrual.
/// </summary>
public static class RebateAccrualStatuses
{
    /// <summary>Accrued and still open: it can be settled.</summary>
    public const string Accrued = "accrued";

    /// <summary>Part of a settlement proposal that is not executed yet.</summary>
    public const string Proposed = "proposed";

    /// <summary>Settled by a credit note or a claim.</summary>
    public const string Settled = "settled";

    /// <summary>Cancelled by the reversal of its accrual run.</summary>
    public const string Reversed = "reversed";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Accrued, Proposed, Settled, Reversed];
}
