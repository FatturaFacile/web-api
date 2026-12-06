// <copyright file="PayablesAgingReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The aging of the payables (what is owed to each supplier by days past the due date), the source of the aging endpoint and of
/// its exports. Amounts are in one currency: items in another currency are not mixed in.
/// </summary>
/// <param name="AsOf">The report date.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="AvailableCurrencies">The currencies of the open items.</param>
/// <param name="Summary">The totals.</param>
/// <param name="Suppliers">The suppliers, the most overdue first.</param>
public sealed record PayablesAgingReport(
    DateOnly AsOf,
    string Currency,
    IReadOnlyList<string> AvailableCurrencies,
    PayablesAgingSummary Summary,
    IReadOnlyList<PayablesAgingSupplier> Suppliers);
