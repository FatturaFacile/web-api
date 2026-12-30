// <copyright file="RetailZReportListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The grid columns of the Z reports.</summary>
public static class RetailZReportListings
{
    /// <summary>Gets the columns of the report list.</summary>
    public static GridColumnMap<PosZReport> Reports { get; } = new GridColumnMap<PosZReport>()
        .Add("report_number", x => x.ReportNumber)
        .Add("sequence_number", x => x.SequenceNumber)
        .Add("generated_at", x => x.GeneratedAt);
}
