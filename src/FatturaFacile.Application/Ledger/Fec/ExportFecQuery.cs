// <copyright file="ExportFecQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Fec;

/// <summary>
/// Exports the Fichier des Ecritures Comptables (FEC) of a fiscal year (Laravel "LocalizationPackController@fec"). Needs accounting
/// access (Laravel policy "viewRegisters").
/// </summary>
public sealed record ExportFecQuery : IQuery<LedgerExportFile>, IYearStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalYearId { get; init; }
}
