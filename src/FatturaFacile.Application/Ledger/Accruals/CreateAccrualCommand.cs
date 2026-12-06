// <copyright file="CreateAccrualCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Computes and posts an accrual or deferral (Laravel "AccrualController@store").
/// </summary>
public sealed record CreateAccrualCommand : ICommand<AccrualDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the type: accrued_revenue, accrued_expense, prepaid_expense or deferred_revenue.
    /// </summary>
    public string? AccrualType { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the total amount of the cost or revenue.
    /// </summary>
    public decimal? TotalAmount { get; init; }

    /// <summary>
    /// Gets the first day of the coverage.
    /// </summary>
    public DateOnly? CoverageStart { get; init; }

    /// <summary>
    /// Gets the last day of the coverage.
    /// </summary>
    public DateOnly? CoverageEnd { get; init; }

    /// <summary>
    /// Gets the cut-off date.
    /// </summary>
    public DateOnly? CutoffDate { get; init; }

    /// <summary>
    /// Gets the income statement account.
    /// </summary>
    public Guid? IncomeStatementAccountId { get; init; }

    /// <summary>
    /// Gets the balance sheet account.
    /// </summary>
    public Guid? BalanceSheetAccountId { get; init; }

    /// <summary>
    /// Gets the cost center, if any.
    /// </summary>
    public Guid? CostCenterId { get; init; }
}
