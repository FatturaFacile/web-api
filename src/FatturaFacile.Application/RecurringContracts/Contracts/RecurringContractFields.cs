// <copyright file="RecurringContractFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The fields a recurring contract is created or changed with. A field that was not sent keeps its value on a change.
/// </summary>
public abstract record RecurringContractFields
{
    /// <summary>Gets the customer (a contact).</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the contract number; generated on creation when absent.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the kind of contract.</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the lifecycle state.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the billing cycle.</summary>
    public Optional<string?> BillingFrequency { get; init; }

    /// <summary>Gets the length of a custom cycle in days.</summary>
    public Optional<int?> CustomIntervalDays { get; init; }

    /// <summary>Gets when a cycle is invoiced.</summary>
    public Optional<string?> BillingTiming { get; init; }

    /// <summary>Gets the next billing day.</summary>
    public Optional<DateOnly?> NextBillingDate { get; init; }

    /// <summary>Gets a value indicating whether the contract renews itself.</summary>
    public Optional<bool?> AutoRenew { get; init; }

    /// <summary>Gets the months a renewal adds.</summary>
    public Optional<int?> RenewalPeriodMonths { get; init; }

    /// <summary>Gets the days of notice.</summary>
    public Optional<int?> NoticePeriodDays { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the payment term.</summary>
    public Optional<Guid?> PaymentTermId { get; init; }

    /// <summary>Gets the payment method.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets a value indicating whether the invoices are issued without review.</summary>
    public Optional<bool?> InvoiceAutoIssue { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines; on a change they replace the stored ones.</summary>
    public Optional<IReadOnlyList<RecurringContractLineInput>?> Lines { get; init; }

    /// <summary>Gets the indexation clause.</summary>
    public Optional<IndexationClauseInput?> IndexationClause { get; init; }
}
