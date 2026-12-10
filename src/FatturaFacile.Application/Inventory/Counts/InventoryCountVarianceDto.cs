// <copyright file="InventoryCountVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The reconciliation view of a count (manager or finance approver only): system, counted and final quantity, the variance per line,
/// the totals, the approval level the variances call for, the approval trail and the link to the adjustment.
/// </summary>
/// <param name="Session">The session, with its warehouse.</param>
/// <param name="Summary">The totals.</param>
/// <param name="Lines">The lines, with every figure.</param>
/// <param name="Approvals">The approval levels, by level.</param>
/// <param name="Adjustment">The adjustment that carries the differences, if any.</param>
public sealed record InventoryCountVarianceDto(
    InventoryCountSessionDto Session,
    InventoryCountVarianceSummaryDto Summary,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Lines,
    IReadOnlyList<InventoryCountApprovalDto> Approvals,
    InventoryCountAdjustmentRefDto? Adjustment);
