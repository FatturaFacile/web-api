// <copyright file="ILedgerRangeReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The inputs the trial balance and the income statement share (Laravel "LedgerRangeReportRequest").
/// </summary>
public interface ILedgerRangeReport
{
    /// <summary>
    /// Gets the first day of the range.
    /// </summary>
    public DateOnly? From { get; }

    /// <summary>
    /// Gets the last day of the range.
    /// </summary>
    public DateOnly? To { get; }

    /// <summary>
    /// Gets the first day of the comparison range.
    /// </summary>
    public DateOnly? CompareFrom { get; }

    /// <summary>
    /// Gets the last day of the comparison range.
    /// </summary>
    public DateOnly? CompareTo { get; }

    /// <summary>
    /// Gets the cost center the postings are limited to.
    /// </summary>
    public Guid? CostCenterId { get; }

    /// <summary>
    /// Gets the profit center the postings are limited to.
    /// </summary>
    public Guid? ProfitCenterId { get; }

    /// <summary>
    /// Gets the project the postings are limited to.
    /// </summary>
    public Guid? ProjectId { get; }

    /// <summary>
    /// Gets the book.
    /// </summary>
    public string? Ledger { get; }

    /// <summary>
    /// Gets the layout of the trial balance: 2 or 4 columns.
    /// </summary>
    public int? Columns { get; }

    /// <summary>
    /// Gets the currency the amounts are translated into.
    /// </summary>
    public string? PresentationCurrency { get; }
}
