// <copyright file="RebateAccrualRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The statuses of a supplier rebate accrual run.
/// </summary>
public static class RebateAccrualRunStatuses
{
    /// <summary>The run accrued its period.</summary>
    public const string Posted = "posted";

    /// <summary>The run was undone.</summary>
    public const string Reversed = "reversed";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Posted, Reversed];
}
