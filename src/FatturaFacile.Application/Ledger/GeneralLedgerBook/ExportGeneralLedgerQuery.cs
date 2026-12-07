// <copyright file="ExportGeneralLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Exports the general ledger of a period as a CSV file or as JSON (Laravel "Accounting\GeneralLedgerController@export", module
/// "ledger").
/// </summary>
/// <param name="FromDate">The first posting day.</param>
/// <param name="ToDate">The last posting day.</param>
/// <param name="AccountCode">The code of the account the listing is restricted to.</param>
/// <param name="Source">The source filter: "all" (default), "invoices", "payments" or "banking".</param>
/// <param name="DateFormat">The date format: "iso" (default) or "european".</param>
/// <param name="Format">The format: "csv" (default) or "json".</param>
public sealed record ExportGeneralLedgerQuery(
    DateOnly? FromDate,
    DateOnly? ToDate,
    string? AccountCode,
    string? Source,
    string? DateFormat,
    string? Format) : IQuery<GeneralLedgerExportOutcome>, IGeneralLedgerFilter
{
    /// <summary>
    /// The format that asks for a CSV file.
    /// </summary>
    public const string CsvFormat = "csv";

    /// <summary>
    /// The format that asks for JSON.
    /// </summary>
    public const string JsonFormat = "json";
}
