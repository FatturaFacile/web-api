// <copyright file="PaymentProposalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// An invoice of a payment proposal as the API shows it (a line of the Laravel "PaymentProposalResource").
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SelectionReason">Why the invoice is proposed: due or discount.</param>
/// <param name="DueDate">The due date of the invoice.</param>
/// <param name="DiscountDeadline">The last day of the early payment discount.</param>
/// <param name="OpenAmount">The amount open on the invoice.</param>
/// <param name="DiscountAmount">The early payment discount taken.</param>
/// <param name="Amount">The amount to pay.</param>
public sealed record PaymentProposalLineDto(
    Guid PassiveInvoiceId,
    Guid SupplierId,
    string SelectionReason,
    DateOnly? DueDate,
    DateOnly? DiscountDeadline,
    decimal OpenAmount,
    decimal DiscountAmount,
    decimal Amount);
