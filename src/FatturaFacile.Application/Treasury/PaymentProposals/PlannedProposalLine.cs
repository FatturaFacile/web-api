// <copyright file="PlannedProposalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// An invoice the planner selected for a payment proposal.
/// </summary>
/// <param name="InvoiceId">The supplier invoice.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Reason">Why the invoice is proposed: due or discount.</param>
/// <param name="DueDate">The due date of the invoice.</param>
/// <param name="DiscountDeadline">The last day of the early payment discount.</param>
/// <param name="OpenAmount">The amount open on the invoice.</param>
/// <param name="DiscountAmount">The early payment discount taken.</param>
/// <param name="Amount">The amount to pay.</param>
public sealed record PlannedProposalLine(
    Guid InvoiceId,
    Guid SupplierId,
    string Reason,
    DateOnly? DueDate,
    DateOnly? DiscountDeadline,
    decimal OpenAmount,
    decimal DiscountAmount,
    decimal Amount);
