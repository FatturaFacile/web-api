// <copyright file="PlannedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A row of a planned payment run: an invoice to pay or a credit note offset.
/// </summary>
/// <param name="OpenItemId">The open item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Kind">The kind of the row (see <see cref="PayableKinds"/>).</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="SelectionReason">Why the row is in the run.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="SkontoPercentage">The cash discount percentage taken.</param>
/// <param name="SkontoDeadline">The deadline of the cash discount.</param>
/// <param name="SkontoAmount">The cash discount taken.</param>
/// <param name="CreditAppliedAmount">The credit notes applied to the invoice.</param>
/// <param name="CashAmount">The cash to transfer.</param>
/// <param name="CreditUsedAmount">The amount of the credit note used.</param>
/// <param name="CreditorIban">The IBAN to pay.</param>
public sealed record PlannedItem(
    Guid OpenItemId,
    Guid SupplierId,
    string Kind,
    string DocumentNumber,
    DateOnly DueDate,
    string SelectionReason,
    decimal OpenAmount,
    decimal? SkontoPercentage,
    DateOnly? SkontoDeadline,
    decimal SkontoAmount,
    decimal CreditAppliedAmount,
    decimal CashAmount,
    decimal CreditUsedAmount,
    string? CreditorIban);
