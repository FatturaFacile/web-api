// <copyright file="ItalianVatSummaryRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// A register of the annual summary.
/// </summary>
/// <param name="Rows">The totals by rate and nature.</param>
/// <param name="Totals">The totals.</param>
public sealed record ItalianVatSummaryRegister(IReadOnlyList<ItalianVatSummaryRow> Rows, ItalianVatSummaryTotals Totals);
