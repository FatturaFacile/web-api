// <copyright file="ExportTaxSettlementStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Exports the Swiss statement of a VAT settlement as a PDF ("pdf" format) or a CSV file (Laravel "TaxSettlementController@statement").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
/// <param name="Format">The format: "pdf", or anything else for CSV.</param>
public sealed record ExportTaxSettlementStatementQuery(Guid Id, string? Format) : IQuery<LedgerExportFile>
{
    /// <summary>
    /// The format that asks for a PDF.
    /// </summary>
    public const string PdfFormat = "pdf";
}
