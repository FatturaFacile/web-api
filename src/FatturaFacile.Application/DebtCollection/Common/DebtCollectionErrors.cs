// <copyright file="DebtCollectionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The business errors of the dunning module (Laravel "DebtCollectionException").</summary>
public static class DebtCollectionErrors
{
    /// <summary>The dunning policy does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PolicyNotFound() => new("debt_collection_policy_not_found", "The dunning policy was not found.", parameters: null);

    /// <summary>The interest rate period does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RateNotFound() => new("debt_collection_rate_not_found", "The interest rate was not found.", parameters: null);

    /// <summary>The enforcement office does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException OfficeNotFound() => new("debt_collection_office_not_found", "The enforcement office was not found.", parameters: null);

    /// <summary>The open item does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ReceivableNotFound() => new("debt_collection_receivable_not_found", "The open item was not found.", parameters: null);

    /// <summary>The customer of the open item does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CustomerNotFound() => new("debt_collection_customer_not_found", "The customer does not exist in this company.", parameters: null);

    /// <summary>A statutory rate cannot be changed or deleted.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException GlobalRateReadOnly() =>
        new("debt_collection_global_readonly", "The statutory rates are read-only; add a rate of your own.");

    /// <summary>The days overdue go down from one level to the next.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LevelsNotAscending() =>
        new("debt_collection_levels_not_ascending", "levels", "The days overdue must not decrease from one level to the next.");

    /// <summary>No policy exists for the jurisdiction.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoPolicy() => new("debt_collection_no_policy", "No dunning policy is configured for this jurisdiction.");

    /// <summary>No rate period covers a day.</summary>
    /// <param name="day">The day, as text.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoInterestRate(string day) =>
        new(
            "debt_collection_no_interest_rate",
            "No interest rate is configured for " + day + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["day"] = day });

    /// <summary>The interest basis is not known.</summary>
    /// <param name="basis">The basis.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InvalidInterestBasis(string basis) =>
        new(
            "debt_collection_invalid_interest_basis",
            "Unknown interest basis [" + basis + "].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["basis"] = basis });
}
