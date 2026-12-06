// <copyright file="PaymentRunPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// What a payment run contains: the rows, the credit note offsets, the transfers and the items left out.
/// </summary>
/// <param name="Items">The rows (invoices first, then the credit notes used).</param>
/// <param name="Offsets">The credit note offsets.</param>
/// <param name="Transfers">The transfers.</param>
/// <param name="Excluded">The due invoices left out.</param>
/// <param name="Totals">The totals.</param>
public sealed record PaymentRunPlan(
    IReadOnlyList<PlannedItem> Items,
    IReadOnlyList<PlannedOffset> Offsets,
    IReadOnlyList<PlannedTransfer> Transfers,
    IReadOnlyList<PlannedExclusion> Excluded,
    PlanTotals Totals);
