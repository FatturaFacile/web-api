// <copyright file="PaymentRunItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A row of a payment run: an invoice paid or a credit note offset.
/// </summary>
/// <param name="Id">The row.</param>
/// <param name="OpenItemId">The open item.</param>
/// <param name="TransferId">The transfer the row belongs to.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="DocumentNumber">The number of the document of the open item.</param>
/// <param name="ItemStatus">The current status of the open item.</param>
/// <param name="Kind">The kind of the row: invoice or credit note.</param>
/// <param name="SelectionReason">Why the row is in the run.</param>
/// <param name="OpenAmount">The open amount when the run was prepared.</param>
/// <param name="SkontoPercentage">The cash discount percentage.</param>
/// <param name="SkontoDeadline">The last day of the cash discount.</param>
/// <param name="SkontoAmount">The cash discount taken.</param>
/// <param name="CreditAppliedAmount">The credit notes offset against the invoice.</param>
/// <param name="CashAmount">The cash transferred for the row.</param>
/// <param name="CreditUsedAmount">The part of the credit note used.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]

public sealed record PaymentRunItemDto(
    Guid Id,
    Guid OpenItemId,
    Guid? TransferId,
    Guid SupplierId,
    string? DocumentNumber,
    string? ItemStatus,
    string Kind,
    string SelectionReason,
    string OpenAmount,
    string? SkontoPercentage,
    DateOnly? SkontoDeadline,
    string SkontoAmount,
    string CreditAppliedAmount,
    string CashAmount,
    string CreditUsedAmount);
