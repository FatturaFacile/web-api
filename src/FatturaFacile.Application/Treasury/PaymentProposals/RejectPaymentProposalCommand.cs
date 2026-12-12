// <copyright file="RejectPaymentProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Rejects a draft payment proposal, with a reason ("POST /api/v1/treasury/payment-proposals/{id}/reject"): its invoices can be
/// proposed again.
/// </summary>
/// <param name="PaymentProposalId">The proposal.</param>
public sealed record RejectPaymentProposalCommand(Guid PaymentProposalId) : ICommand<PaymentProposalDto>, ITransactionalRequest
{
    /// <summary>Gets why the proposal is rejected, at most 1000 characters.</summary>
    public Optional<string?> Reason { get; init; }
}
