// <copyright file="GetAccountLedgerReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Reads the ledger card of an account (Laravel "LedgerReportController@accountLedger"). An unknown account is a 404.
/// </summary>
public sealed record GetAccountLedgerReportQuery : IQuery<AccountLedgerReportDto>
{
    /// <summary>
    /// The size of a page when none is given.
    /// </summary>
    public const int DefaultPerPage = 100;

    /// <summary>
    /// The largest size of a page.
    /// </summary>
    public const int MaxPerPage = 500;

    /// <summary>
    /// Gets the account.
    /// </summary>
    public Guid? AccountId { get; init; }

    /// <summary>
    /// Gets the first day.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets the last day.
    /// </summary>
    public DateOnly? To { get; init; }

    /// <summary>
    /// Gets the page, from 1.
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// Gets the size of a page, from 1 to 500.
    /// </summary>
    public int? PerPage { get; init; }

    /// <summary>
    /// Gets the cost center the postings are limited to.
    /// </summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the profit center the postings are limited to.
    /// </summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>
    /// Gets the project the postings are limited to.
    /// </summary>
    public Guid? ProjectId { get; init; }

    /// <summary>
    /// Gets the book.
    /// </summary>
    public string? Ledger { get; init; }
}
