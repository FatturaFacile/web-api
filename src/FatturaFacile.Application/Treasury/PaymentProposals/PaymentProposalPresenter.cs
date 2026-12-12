// <copyright file="PaymentProposalPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Turns the payment proposal entities into the shapes the API shows.
/// </summary>
public static class PaymentProposalPresenter
{
    /// <summary>
    /// Presents a payment proposal.
    /// </summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="lines">The invoices of the proposal, or <see langword="null"/> to leave them out (a list).</param>
    /// <returns>The proposal as the API shows it.</returns>
    public static PaymentProposalDto Present(PaymentProposal proposal, IEnumerable<PaymentProposalLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        return new PaymentProposalDto(
            proposal.Id,
            proposal.ProposalNumber,
            proposal.Status,
            proposal.BankAccountId,
            proposal.Format,
            proposal.ExecutionDate,
            proposal.DueUntil,
            proposal.IncludeDiscounts,
            proposal.Currency,
            proposal.TotalAmount,
            proposal.TotalDiscount,
            proposal.ItemCount,
            proposal.CreatedBy,
            proposal.ApprovedBy,
            proposal.ApprovedAt,
            proposal.RejectionReason,
            proposal.PaymentBatchId,
            lines?.OrderBy(l => l.DueDate).ThenBy(l => l.Id).Select(Present).ToList());
    }

    private static PaymentProposalLineDto Present(PaymentProposalLine line) =>
        new(line.PassiveInvoiceId, line.SupplierId, line.SelectionReason, line.DueDate, line.DiscountDeadline, line.OpenAmount, line.DiscountAmount, line.Amount);
}
