// <copyright file="SaveCreditLimitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Creates a credit limit (no <see cref="Id"/>) or updates one ("POST" and "PUT" on
/// "/api/v1/invoicing/receivables/credit-limits", Laravel "StoreCustomerCreditLimitRequest" and
/// "UpdateCustomerCreditLimitRequest"). On update the customer stays as it is and the sent fields are the ones that change.
/// </summary>
/// <param name="Id">The limit to update, or <see langword="null"/> to create one.</param>
public sealed record SaveCreditLimitCommand(Guid? Id = null) : ICommand<CreditLimitDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer (required on create, must exist).
    /// </summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>
    /// Gets the currency (required on create, three characters).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the granted limit (required on create).
    /// </summary>
    public Optional<decimal?> GrantedLimit { get; init; }

    /// <summary>
    /// Gets the insured limit (zero when omitted on create).
    /// </summary>
    public Optional<decimal?> InsuredLimit { get; init; }

    /// <summary>
    /// Gets the insurer name (at most 150 characters).
    /// </summary>
    public Optional<string?> InsurerName { get; init; }

    /// <summary>
    /// Gets the insurance policy number (at most 100 characters).
    /// </summary>
    public Optional<string?> PolicyNumber { get; init; }

    /// <summary>
    /// Gets the percentage of the insured limit the insurer covers (0 to 100, zero when omitted on create).
    /// </summary>
    public Optional<decimal?> CoveragePercentage { get; init; }

    /// <summary>
    /// Gets the days past due the customer is allowed (0 to 3650).
    /// </summary>
    public Optional<int?> MaxOverdueDays { get; init; }

    /// <summary>
    /// Gets the overdue amount that is tolerated (zero when omitted on create).
    /// </summary>
    public Optional<decimal?> OverdueToleranceAmount { get; init; }

    /// <summary>
    /// Gets the reaction to a breach (required on create: "warning", "block_order", "block_delivery_note" or "credit_hold").
    /// </summary>
    public Optional<string?> ReactionPolicy { get; init; }

    /// <summary>
    /// Gets the first day of validity (required on create).
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity (not before the first one).
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the limit is active (true when omitted on create).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
