// <copyright file="ExportWithholdingCertificationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Exports the withholdings of a year, added up by supplier, type and reason, as a CSV file for the annual certifications (Laravel
/// "WithholdingSettlementController@certificationExport").
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ExportWithholdingCertificationQuery(int? Year) : IQuery<LedgerExportFile>;
