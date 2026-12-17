// <copyright file="WipSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The statutory valuation schedule of the open orders.</summary>
/// <param name="Standard">The standard.</param>
/// <param name="LegalBasis">The legal basis.</param>
/// <param name="Rows">The orders.</param>
/// <param name="Totals">The totals.</param>
public sealed record WipSchedule(
    string Standard,
    string LegalBasis,
    IReadOnlyList<WipRow> Rows,
    WipAmounts Totals);
