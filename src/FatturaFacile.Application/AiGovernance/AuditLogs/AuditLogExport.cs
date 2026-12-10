// <copyright file="AuditLogExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The export of the register: the JSON rows with the verification of the chain, or the CSV file.
/// </summary>
/// <param name="Json">The JSON rows, or null for a file.</param>
/// <param name="File">The CSV file, or null for the JSON rows.</param>
public sealed record AuditLogExport(AuditLogJsonExport? Json, AuditLogFile? File)
{
    /// <summary>The content type of the CSV file.</summary>
    public const string CsvContentType = "text/csv; charset=UTF-8";
}
