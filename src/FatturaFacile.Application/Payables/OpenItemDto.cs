// <copyright file="OpenItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A supplier open item with its cash-discount figures, in the contract of the "accounts-payable" API (Laravel
/// "OpenItemResource"): the amounts are two-decimal texts and the names are the ones of the domain.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier; null when the supplier is unknown or unnamed.</param>
/// <param name="PassiveInvoiceId">The received document the item mirrors.</param>
/// <param name="Source">Where the item comes from.</param>
/// <param name="Kind">"invoice" or "credit_note".</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DocumentDate">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OriginalAmount">The original amount.</param>
/// <param name="PaidAmount">What was paid.</param>
/// <param name="DiscountTakenAmount">The cash discount taken so far.</param>
/// <param name="OpenAmount">What is still to settle.</param>
/// <param name="CreditorIban">The IBAN to pay.</param>
/// <param name="Status">The status of the item.</param>
/// <param name="Hold">The dispute or block, when held.</param>
/// <param name="PaymentBlock">Why the item cannot be put in a payment run right now; null when it can.</param>
/// <param name="PaymentRunId">The payment run that reserves the item.</param>
/// <param name="DaysPastDue">The days past the due date today (never negative).</param>
/// <param name="Notes">The notes.</param>
/// <param name="SkontoEligible">Whether the discount can still be earned.</param>
/// <param name="SkontoPercentage">The discount percentage of the terms.</param>
/// <param name="SkontoDeadlineDate">The last day the discount applies.</param>
/// <param name="SkontoDaysRemaining">The days left to the deadline.</param>
/// <param name="SkontoSavingsAmount">The discount that can still be earned.</param>
/// <param name="NetPayableWithSkonto">The amount to pay taking the discount.</param>
/// <param name="StandardAmount">The amount to pay without the discount.</param>
/// <param name="SkontoTermsSource">Where the terms come from.</param>
/// <param name="SkontoNetDays">The net payment days of the terms.</param>
/// <param name="CreatedAt">When the item was created (ISO 8601).</param>
/// <param name="UpdatedAt">When the item was last changed (ISO 8601).</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record OpenItemDto(
    Guid Id,
    Guid SupplierId,
    string? SupplierName,
    Guid? PassiveInvoiceId,
    string Source,
    string Kind,
    string DocumentNumber,
    DateOnly DocumentDate,
    DateOnly DueDate,
    string Currency,
    string OriginalAmount,
    string PaidAmount,
    string DiscountTakenAmount,
    string OpenAmount,
    string? CreditorIban,
    string Status,
    OpenItemHoldDto? Hold,
    string? PaymentBlock,
    Guid? PaymentRunId,
    int DaysPastDue,
    string? Notes,
    bool SkontoEligible,
    string? SkontoPercentage,
    DateOnly? SkontoDeadlineDate,
    int? SkontoDaysRemaining,
    string SkontoSavingsAmount,
    string NetPayableWithSkonto,
    string StandardAmount,
    string? SkontoTermsSource,
    int? SkontoNetDays,
    string? CreatedAt,
    string? UpdatedAt);
