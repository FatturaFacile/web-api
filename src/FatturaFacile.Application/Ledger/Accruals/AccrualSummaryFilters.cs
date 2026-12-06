// <copyright file="AccrualSummaryFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The filters of the accruals schedule (Laravel "AccrualSummaryRequest"), shared by the summary and the reconciliation export.
/// </summary>
public record AccrualSummaryFilters
{
    /// <summary>
    /// The maximum length of the search text.
    /// </summary>
    public const int SearchMaxLength = 120;

    /// <summary>
    /// Gets the fiscal year; the year of the code, or the current one, when empty.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the year code to look the fiscal year up by.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the accrual type filter.
    /// </summary>
    public string? AccrualType { get; init; }

    /// <summary>
    /// Gets the account filter: an income statement or balance sheet account of the item.
    /// </summary>
    public Guid? AccountId { get; init; }

    /// <summary>
    /// Gets the source type filter.
    /// </summary>
    public string? SourceType { get; init; }

    /// <summary>
    /// Gets the status filter: calculated, closing_posted or reversal_posted.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Gets the date the competence must end on or after.
    /// </summary>
    public DateOnly? CompetenceFrom { get; init; }

    /// <summary>
    /// Gets the date the competence must start on or before.
    /// </summary>
    public DateOnly? CompetenceTo { get; init; }

    /// <summary>
    /// Gets the text to look for in the description, document number and accounts.
    /// </summary>
    public string? Search { get; init; }
}
