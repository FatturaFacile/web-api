// <copyright file="ApplySmartProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Books the proposal and returns the reconciled line.</summary>
/// <param name="data">The repositories.</param>
/// <param name="applier">The applier.</param>
/// <param name="currentUser">The user.</param>
public sealed class ApplySmartProposalCommandHandler(SmartRepositories data, SmartProposalApplier applier, ICurrentUserService currentUser)
    : IRequestHandler<ApplySmartProposalCommand, SmartLineDto>
{
    /// <inheritdoc/>
    public Task<SmartLineDto> Handle(ApplySmartProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ProposalId, cancellationToken);
    }

    private async Task<SmartLineDto> HandleCoreAsync(Guid proposalId, CancellationToken cancellationToken)
    {
        var line = await applier.ApplyAsync(proposalId, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        var proposal = await data.Proposals.GetByIdAsync(proposalId, cancellationToken).ConfigureAwait(false);
        return SmartPresenter.Present(line, proposal is not null ? [proposal] : []);
    }
}
