// <copyright file="GetBalanceSheetReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Reads the balance sheet at a date (Laravel "LedgerReportController@balanceSheet").
/// </summary>
public sealed record GetBalanceSheetReportQuery : IQuery<BalanceSheetReportDto>
{
    /// <summary>
    /// Gets the date of the balance sheet.
    /// </summary>
    public DateOnly? AsOf { get; init; }

    /// <summary>
    /// Gets the date to compare with.
    /// </summary>
    public DateOnly? CompareAsOf { get; init; }

    /// <summary>
    /// Gets the currency the amounts are translated into.
    /// </summary>
    public string? PresentationCurrency { get; init; }
}
