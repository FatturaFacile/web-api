// <copyright file="ExportTaxSettlementLipeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Exports the LIPE communication of a VAT settlement as an XML file (Laravel "TaxSettlementController@lipe").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record ExportTaxSettlementLipeQuery(Guid Id) : IQuery<LedgerExportFile>;
