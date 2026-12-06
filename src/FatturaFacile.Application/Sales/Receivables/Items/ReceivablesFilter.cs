// <copyright file="ReceivablesFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The raw query-string filters of the receivables endpoints (Laravel "ReceivablesQueryRequest"). Dates, booleans and enums
/// are kept as text so the validator can report them on the snake_case field names.
/// </summary>
/// <param name="CustomerId">The customer; <see cref="Guid.Empty"/> when the value is not a UUID.</param>
/// <param name="DocumentType">The document type (invoice or debit_note).</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="Status">The receivable status.</param>
public sealed record ReceivablesFilter(Guid? CustomerId = null, string? DocumentType = null, string? Currency = null, string? Status = null)
{
    /// <summary>
    /// Gets the aging bucket key.
    /// </summary>
    public string? Bucket { get; init; }

    /// <summary>
    /// Gets the open-only flag as text.
    /// </summary>
    public string? OpenOnly { get; init; }

    /// <summary>
    /// Gets the lower bound of the due date.
    /// </summary>
    public string? DueFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the due date.
    /// </summary>
    public string? DueTo { get; init; }

    /// <summary>
    /// Gets the lower bound of the issue date.
    /// </summary>
    public string? IssuedFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the issue date.
    /// </summary>
    public string? IssuedTo { get; init; }

    /// <summary>
    /// Gets the lower bound of the value date.
    /// </summary>
    public string? ValueFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the value date.
    /// </summary>
    public string? ValueTo { get; init; }

    /// <summary>
    /// Gets the start of the period (ledger and statement).
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Gets the end of the period (ledger and statement).
    /// </summary>
    public string? To { get; init; }
}
