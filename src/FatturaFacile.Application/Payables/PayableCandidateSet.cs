// <copyright file="PayableCandidateSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The invoices and credit notes that may be proposed for payment, and the due invoices left out because they are held or not
/// approved for payment.
/// </summary>
/// <param name="Debits">The invoices that may be paid.</param>
/// <param name="Credits">The credit notes that may be offset.</param>
/// <param name="Excluded">The due invoices left out.</param>
public sealed record PayableCandidateSet(
    IReadOnlyList<PayableOpenItem> Debits,
    IReadOnlyList<PayableOpenItem> Credits,
    IReadOnlyList<PlannedExclusion> Excluded);
