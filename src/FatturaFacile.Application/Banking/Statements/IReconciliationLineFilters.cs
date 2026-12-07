// <copyright file="IReconciliationLineFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The filters and the paging the reconciliation worklists have in common (Laravel "ReconciliationTransactionsRequest" and
/// "ReconciliationExceptionsRequest"). The values are kept as they were sent, so that the validator can tell a wrong type.
/// </summary>
public interface IReconciliationLineFilters
{
    /// <summary>
    /// Gets the direction filter: "credit" or "debit".
    /// </summary>
    public string? Direction { get; }

    /// <summary>
    /// Gets the statement filter (a UUID).
    /// </summary>
    public string? StatementId { get; }

    /// <summary>
    /// Gets the text searched in the description, the references and the counterpart (at most 100 characters).
    /// </summary>
    public string? Search { get; }

    /// <summary>
    /// Gets the 1-based page.
    /// </summary>
    public string? Page { get; }

    /// <summary>
    /// Gets the page size (5 to 100).
    /// </summary>
    public string? PerPage { get; }
}
