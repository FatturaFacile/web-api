// <copyright file="ExportAuditLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Exports the register for EU AI Act and nLPD inspections (Laravel "AuditLogController@export"), with the same filters as the
/// list: the CSV file by default, or the JSON rows with the verification of the chain when the format is "json".
/// </summary>
/// <param name="Filter">The filters of the register.</param>
/// <param name="Format">"csv" (default) or "json".</param>
public sealed record ExportAuditLogsQuery(AuditLogFilter Filter, string? Format) : IQuery<AuditLogExport>;
