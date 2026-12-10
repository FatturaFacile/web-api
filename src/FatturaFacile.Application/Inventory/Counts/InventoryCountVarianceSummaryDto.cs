// <copyright file="InventoryCountVarianceSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The totals of the reconciliation of a count.
/// </summary>
/// <param name="Lines">The lines of the session.</param>
/// <param name="CountedLines">The lines that were counted.</param>
/// <param name="UncountedLines">The lines still to count.</param>
/// <param name="DifferingLines">The counted lines that differ from the system.</param>
/// <param name="RecountPendingLines">The lines waiting for a recount.</param>
/// <param name="SystemValueTotal">The value of the system quantities ("0.00").</param>
/// <param name="GrossVarianceValue">The sum of the absolute differences in value ("0.00").</param>
/// <param name="NetVarianceValue">The sum of the differences in value ("0.00").</param>
/// <param name="ApprovalMode">The approval mode of the policy.</param>
/// <param name="SuggestedApprovalLevel">The approval level the differences call for (multi-level mode only).</param>
/// <param name="WithinTolerance">Whether the differences are within the tolerance of the policy.</param>
public sealed record InventoryCountVarianceSummaryDto(
    int Lines,
    int CountedLines,
    int UncountedLines,
    int DifferingLines,
    int RecountPendingLines,
    string SystemValueTotal,
    string GrossVarianceValue,
    string NetVarianceValue,
    string ApprovalMode,
    int? SuggestedApprovalLevel,
    bool WithinTolerance);
