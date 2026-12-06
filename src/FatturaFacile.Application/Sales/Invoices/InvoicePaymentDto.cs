// <copyright file="InvoicePaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A payment of an invoice as exposed by the API (Laravel "PaymentResource"): the stored attributes except "deleted_at".
/// </summary>
/// <param name="Id">The payment identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="InvoiceId">The invoice that was paid.</param>
/// <param name="Amount">The collected amount, serialized with two decimals.</param>
/// <param name="PaidAt">The day the amount was collected.</param>
/// <param name="PaymentMethod">The payment method code.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Type">The payment type.</param>
/// <param name="BankStatementLineId">The bank statement line that matched the payment.</param>
/// <param name="BankAccountId">The bank account that received the payment.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record InvoicePaymentDto(
    Guid Id,
    Guid? TenantId,
    Guid InvoiceId,
    [property: FixedScaleDecimal(2)] decimal Amount,
    DateOnly PaidAt,
    string? PaymentMethod,
    string? Reference,
    string? Notes,
    string Type,
    Guid? BankStatementLineId,
    Guid? BankAccountId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
