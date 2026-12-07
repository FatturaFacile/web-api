// <copyright file="AuditTrailExportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// What the audit trail export answers: the events as JSON data, or the CSV file.
/// </summary>
/// <param name="Rows">The events.</param>
/// <param name="File">The CSV file; <see langword="null"/> when JSON was asked for.</param>
public sealed record AuditTrailExportResult(IReadOnlyList<AuditTrailRowDto> Rows, LedgerExportFile? File)
{
    /// <summary>
    /// Gets a value indicating whether the answer is a file.
    /// </summary>
    public bool IsFile => File is not null;
}
