// <copyright file="RejectPaymentProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Handles <see cref="RejectPaymentProposalCommand"/> (Laravel "PaymentProposalService::reject").
/// </summary>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectPaymentProposalCommandHandler(IRepository<PaymentProposal> proposals, IRepository<PaymentProposalLine> proposalLines, IUnitOfWork unitOfWork)
    : IRequestHandler<RejectPaymentProposalCommand, PaymentProposalDto>
{
    /// <inheritdoc/>
    public Task<PaymentProposalDto> Handle(RejectPaymentProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentProposalDto> HandleCoreAsync(RejectPaymentProposalCommand command, CancellationToken cancellationToken)
    {
        var proposal = await proposals.GetByIdAsync(command.PaymentProposalId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentProposalNotFound();
        if (!proposal.IsDraft)
        {
            throw TreasuryErrors.ProposalNotDraft(proposal.ProposalNumber, proposal.Status);
        }

        proposal.Reject(command.Reason.Value!);
        proposals.Update(proposal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var proposalId = proposal.Id;
        var lines = await proposalLines.ListAsync(l => l.PaymentProposalId == proposalId, cancellationToken).ConfigureAwait(false);
        return PaymentProposalPresenter.Present(proposal, lines);
    }
}
