// <copyright file="ExportVatPeriodSettlementXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Exports a VAT period settlement as an XML file (Laravel "VatPeriodSettlementController@exportXml").
/// </summary>
/// <param name="Id">The period settlement identifier.</param>
public sealed record ExportVatPeriodSettlementXmlQuery(Guid Id) : IQuery<LedgerExportFile>;
