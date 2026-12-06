// <copyright file="ExportJournalBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Exports the libro giornale of a fiscal year as a CSV file (Laravel "JournalBookController@export"): the posted and reversed entries in
/// order of posting date and progressive journal number, one row per line.
/// </summary>
public sealed record ExportJournalBookQuery : IQuery<LedgerExportFile>
{
    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the first posting date to include.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets the last posting date to include.
    /// </summary>
    public DateOnly? To { get; init; }
}
