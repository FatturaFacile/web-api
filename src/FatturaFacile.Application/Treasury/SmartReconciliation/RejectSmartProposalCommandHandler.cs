// <copyright file="RejectSmartProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Rejects a pending proposal.</summary>
/// <param name="data">The repositories.</param>
public sealed class RejectSmartProposalCommandHandler(SmartRepositories data) : IRequestHandler<RejectSmartProposalCommand, SmartProposalDto>
{
    /// <inheritdoc/>
    public Task<SmartProposalDto> Handle(RejectSmartProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ProposalId, cancellationToken);
    }

    private async Task<SmartProposalDto> HandleCoreAsync(Guid proposalId, CancellationToken cancellationToken)
    {
        var proposal = await data.Proposals.GetByIdAsync(proposalId, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.ProposalNotFound();
        if (!string.Equals(proposal.Status, ReconciliationProposalStatuses.Pending, StringComparison.Ordinal))
        {
            throw SmartReconciliationErrors.NotPending();
        }

        proposal.Status = ReconciliationProposalStatuses.Rejected;
        data.Proposals.Update(proposal);
        return SmartPresenter.Present(proposal);
    }
}
