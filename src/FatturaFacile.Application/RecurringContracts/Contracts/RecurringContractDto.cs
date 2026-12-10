// <copyright file="RecurringContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// A recurring contract as the API returns it (Laravel "RecurringContractResource"). The amounts are decimal strings with four
/// decimals.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="TenantId">The company.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Customer">The summary of the customer.</param>
/// <param name="ContractNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="ContractType">The kind of contract.</param>
/// <param name="Status">The lifecycle state.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="BillingFrequency">The billing cycle.</param>
/// <param name="CustomIntervalDays">The length of a custom cycle in days.</param>
/// <param name="BillingTiming">Advance or arrears.</param>
/// <param name="NextBillingDate">The next billing day.</param>
/// <param name="LastBilledDate">The last billing day.</param>
/// <param name="AutoRenew">Whether the contract renews itself.</param>
/// <param name="RenewalPeriodMonths">The months a renewal adds.</param>
/// <param name="NoticePeriodDays">The days of notice.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentTermId">The payment term.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="InvoiceAutoIssue">Whether the invoices are issued without review.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CancellationReason">Why the contract was cancelled.</param>
/// <param name="CancelledAt">When it was cancelled.</param>
/// <param name="Subtotal">The net amount of a billing cycle.</param>
/// <param name="Total">The gross amount of a billing cycle.</param>
/// <param name="Lines">The lines.</param>
/// <param name="IndexationClause">The active indexation clause.</param>
/// <param name="CreatedAt">When the contract was created.</param>
/// <param name="UpdatedAt">When the contract last changed.</param>
public sealed record RecurringContractDto(
    Guid Id,
    Guid? TenantId,
    Guid CustomerId,
    ContractCustomerDto? Customer,
    string ContractNumber,
    string Title,
    string ContractType,
    string Status,
    DateOnly StartDate,
    DateOnly? EndDate,
    string BillingFrequency,
    int? CustomIntervalDays,
    string BillingTiming,
    DateOnly NextBillingDate,
    DateOnly? LastBilledDate,
    bool AutoRenew,
    int? RenewalPeriodMonths,
    int NoticePeriodDays,
    string Currency,
    Guid? PaymentTermId,
    string? PaymentMethod,
    bool InvoiceAutoIssue,
    string? Notes,
    string? CancellationReason,
    DateTime? CancelledAt,
    string Subtotal,
    string Total,
    IReadOnlyList<RecurringContractLineDto> Lines,
    IndexationClauseDto? IndexationClause,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Gets the indexation history; only the detail view and the change answer carry it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IndexationLogDto>? IndexationLogs { get; init; }
}
