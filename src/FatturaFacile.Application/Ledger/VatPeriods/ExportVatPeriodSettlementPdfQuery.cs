// <copyright file="ExportVatPeriodSettlementPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Exports a VAT period settlement as a PDF file (Laravel "VatPeriodSettlementController@exportPdf").
/// </summary>
/// <param name="Id">The period settlement identifier.</param>
public sealed record ExportVatPeriodSettlementPdfQuery(Guid Id) : IQuery<LedgerExportFile>;
