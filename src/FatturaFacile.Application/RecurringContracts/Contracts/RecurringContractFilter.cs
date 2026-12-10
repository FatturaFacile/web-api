// <copyright file="RecurringContractFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The query-string filters of the contract list ("status", "contract_type", "customer_id", "due_before",
/// "renewing_within_days", "search"), kept as text until the validator has checked them.
/// </summary>
public sealed record RecurringContractFilter
{
    /// <summary>Gets the state to keep.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the kind of contract to keep.</summary>
    public string? ContractType { get; init; }

    /// <summary>Gets the customer to keep (a UUID).</summary>
    public string? CustomerId { get; init; }

    /// <summary>Gets the day the next billing must not pass ("yyyy-MM-dd").</summary>
    public string? DueBefore { get; init; }

    /// <summary>Gets the number of days within which the contract must end.</summary>
    public string? RenewingWithinDays { get; init; }

    /// <summary>Gets the text to look for in the number, the title and the customer name.</summary>
    public string? Search { get; init; }
}
