// <copyright file="PaymentRunPlanItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A row of the plan of a payment run (Laravel "PaymentRunPlanner" item).
/// </summary>
/// <param name="OpenItemId">The open item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Kind">The kind of the row: invoice or credit note.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="SelectionReason">Why the row is in the plan.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="SkontoPercentage">The cash discount percentage.</param>
/// <param name="SkontoDeadline">The last day of the cash discount.</param>
/// <param name="SkontoAmount">The cash discount taken.</param>
/// <param name="CreditAppliedAmount">The credit notes offset against the invoice.</param>
/// <param name="CashAmount">The cash transferred for the row.</param>
/// <param name="CreditUsedAmount">The part of the credit note used.</param>
/// <param name="CreditorIban">The IBAN of the creditor.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]

public sealed record PaymentRunPlanItemDto(
    Guid OpenItemId,
    Guid SupplierId,
    string Kind,
    string DocumentNumber,
    DateOnly DueDate,
    string SelectionReason,
    string OpenAmount,
    string? SkontoPercentage,
    DateOnly? SkontoDeadline,
    string SkontoAmount,
    string CreditAppliedAmount,
    string CashAmount,
    string CreditUsedAmount,
    string? CreditorIban);
