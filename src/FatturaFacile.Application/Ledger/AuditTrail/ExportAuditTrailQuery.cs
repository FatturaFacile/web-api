// <copyright file="ExportAuditTrailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// Exports the audit trail of the journals of a range of days (Laravel "LedgerReportController@auditTrail"): a CSV file, or the events
/// as JSON data with the format "json".
/// </summary>
public sealed record ExportAuditTrailQuery : IQuery<AuditTrailExportResult>
{
    /// <summary>
    /// The CSV format (the default).
    /// </summary>
    public const string Csv = "csv";

    /// <summary>
    /// The JSON format.
    /// </summary>
    public const string Json = "json";

    /// <summary>
    /// Gets the first day.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets the last day.
    /// </summary>
    public DateOnly? To { get; init; }

    /// <summary>
    /// Gets the format: csv or json.
    /// </summary>
    public string? Format { get; init; }
}
