// <copyright file="InvoiceInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// An installment of the payment schedule of an invoice, with what is paid and still open on it (Laravel
/// "InvoiceInstallmentService::scheduleOf"; the amounts are decimal strings).
/// </summary>
/// <param name="Sequence">The position inside the schedule (one-based).</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount due on that date.</param>
/// <param name="Paid">The part of the amount already paid.</param>
/// <param name="Open">The part of the amount still to pay.</param>
public sealed record InvoiceInstallmentDto(
    int Sequence,
    DateOnly? DueDate,
    [property: FixedScaleDecimal(2)] decimal Amount,
    [property: FixedScaleDecimal(2)] decimal Paid,
    [property: FixedScaleDecimal(2)] decimal Open);
