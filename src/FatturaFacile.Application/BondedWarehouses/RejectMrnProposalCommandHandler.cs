// <copyright file="RejectMrnProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="RejectMrnProposalCommand"/>.
/// </summary>
/// <param name="proposals">The proposals.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectMrnProposalCommandHandler(IRepository<BondedMrnLotProposal> proposals, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RejectMrnProposalCommand, MrnLotProposalDto>
{
    /// <inheritdoc/>
    public Task<MrnLotProposalDto> Handle(RejectMrnProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrnLotProposalDto> HandleCoreAsync(RejectMrnProposalCommand request, CancellationToken cancellationToken)
    {
        var proposal = await proposals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.ProposalNotFound();
        if (!string.Equals(proposal.Status, BondedWarehouseVocabulary.ProposalPending, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.ProposalNotPending();
        }

        proposal.Status = BondedWarehouseVocabulary.ProposalRejected;
        proposal.FailureReason = request.Reason;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MrnLotProposalDto>(proposal);
    }
}
