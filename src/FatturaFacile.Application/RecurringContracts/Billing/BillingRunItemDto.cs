// <copyright file="BillingRunItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// What a billing run did with one contract (Laravel "RecurringBillingRunItemResource").
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="RunId">The run.</param>
/// <param name="RecurringContractId">The contract.</param>
/// <param name="ContractNumber">The contract number.</param>
/// <param name="CustomerName">The company name of the customer.</param>
/// <param name="BillingPeriodStart">The first day of the cycle.</param>
/// <param name="BillingPeriodEnd">The last day of the cycle.</param>
/// <param name="IdempotencyKey">The key of the contract and cycle.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceTotal">The gross total of the invoice.</param>
/// <param name="Status">The outcome.</param>
/// <param name="ErrorMessage">Why the item was skipped or failed.</param>
/// <param name="CreatedAt">When the item was created.</param>
public sealed record BillingRunItemDto(
    Guid Id,
    Guid RunId,
    Guid RecurringContractId,
    string? ContractNumber,
    string? CustomerName,
    DateOnly BillingPeriodStart,
    DateOnly BillingPeriodEnd,
    string IdempotencyKey,
    Guid? InvoiceId,
    string? InvoiceNumber,
    string? InvoiceTotal,
    string Status,
    string? ErrorMessage,
    DateTime? CreatedAt);
