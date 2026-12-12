// <copyright file="AdvanceReplacementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of an advance replacement (Laravel "AdvanceReplacement::Statuses").
/// </summary>
public static class AdvanceReplacementStatuses
{
    /// <summary>The replacement shipped and the defective unit is expected back before the due date.</summary>
    public const string PendingDefectiveReturn = "pending_defective_return";

    /// <summary>The defective unit came back and the commitment is closed without penalty.</summary>
    public const string DefectiveReceived = "defective_received";

    /// <summary>The defective unit did not come back in time and the penalty was invoiced.</summary>
    public const string OverdueBilled = "overdue_billed";

    /// <summary>The replacement was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingDefectiveReturn, DefectiveReceived, OverdueBilled, Cancelled];

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a known status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
