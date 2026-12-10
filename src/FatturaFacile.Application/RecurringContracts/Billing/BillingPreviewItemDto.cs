// <copyright file="BillingPreviewItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// A contract that is due for billing, with the invoice it would produce (Laravel "PeriodicBillingBatchProcessor::previewDueContracts").
/// </summary>
/// <param name="ContractId">The contract.</param>
/// <param name="ContractNumber">The contract number.</param>
/// <param name="CustomerName">The company name of the customer, or "N/A".</param>
/// <param name="Currency">The currency.</param>
/// <param name="PeriodStart">The first day of the cycle.</param>
/// <param name="PeriodEnd">The last day of the cycle.</param>
/// <param name="NextBillingDate">The day the contract is due.</param>
/// <param name="Subtotal">The net amount of the cycle.</param>
/// <param name="Tax">The VAT of the cycle.</param>
/// <param name="Total">The gross amount of the cycle.</param>
/// <param name="IdempotencyKey">The key of the contract and cycle.</param>
/// <param name="IsAlreadyBilled">Whether a successful run already billed the cycle.</param>
public sealed record BillingPreviewItemDto(
    Guid ContractId,
    string ContractNumber,
    string CustomerName,
    string Currency,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly NextBillingDate,
    string Subtotal,
    string Tax,
    string Total,
    string IdempotencyKey,
    bool IsAlreadyBilled);
