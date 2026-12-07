// <copyright file="ExportTaxSettlementSwissXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Exports the ESTV XML of a Swiss VAT settlement (Laravel "TaxSettlementController@swissXml").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record ExportTaxSettlementSwissXmlQuery(Guid Id) : IQuery<LedgerExportFile>;
