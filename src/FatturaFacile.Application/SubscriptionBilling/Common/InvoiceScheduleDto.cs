// <copyright file="InvoiceScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A billed period of a subscription.
/// </summary>
/// <param name="Id">The period.</param>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="BillingKind">The kind of period: recurring, proration or credit.</param>
/// <param name="Status">The status.</param>
/// <param name="ServicePeriodStart">The first day of the service.</param>
/// <param name="ServicePeriodEnd">The last day of the service.</param>
/// <param name="ScheduledBillingDate">The date it is billed.</param>
/// <param name="NetAmount">The net amount (negative for a credit).</param>
/// <param name="GrossAmount">The gross amount (negative for a credit).</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice, when the invoices are loaded.</param>
/// <param name="InvoiceStatus">The status of the invoice, when the invoices are loaded.</param>
/// <param name="PaymentStatus">The payment status of the invoice, when the invoices are loaded.</param>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="BillingRunId">The billing run.</param>
/// <param name="Error">The error of a failed or skipped period.</param>
/// <param name="CreatedAt">When the period was created.</param>
public sealed record InvoiceScheduleDto(
    Guid Id,
    Guid SubscriptionId,
    string BillingKind,
    string Status,
    DateOnly ServicePeriodStart,
    DateOnly ServicePeriodEnd,
    DateOnly ScheduledBillingDate,
    decimal NetAmount,
    decimal GrossAmount,
    Guid? InvoiceId,
    string? InvoiceNumber,
    string? InvoiceStatus,
    string? PaymentStatus,
    Guid? CreditNoteId,
    Guid? BillingRunId,
    string? Error,
    DateTime? CreatedAt);
