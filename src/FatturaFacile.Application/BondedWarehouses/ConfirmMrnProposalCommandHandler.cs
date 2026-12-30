// <copyright file="ConfirmMrnProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="ConfirmMrnProposalCommand"/>.
/// </summary>
/// <param name="proposals">The proposals.</param>
/// <param name="confirmer">The proposal confirmer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="publisher">The publisher.</param>
public sealed class ConfirmMrnProposalCommandHandler(
    IRepository<BondedMrnLotProposal> proposals,
    MrnProposalConfirmer confirmer,
    IUnitOfWork unitOfWork,
    IPublisher publisher)
    : IRequestHandler<ConfirmMrnProposalCommand, ConfirmedMrnLotDto>
{
    /// <inheritdoc/>
    public Task<ConfirmedMrnLotDto> Handle(ConfirmMrnProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConfirmedMrnLotDto> HandleCoreAsync(ConfirmMrnProposalCommand request, CancellationToken cancellationToken)
    {
        var proposal = await proposals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.ProposalNotFound();
        var lot = await confirmer.ConfirmAsync(proposal, request.Choices, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await publisher.Publish(new BondedMrnLotRegisteredNotification(lot.Id, lot.AuthorizationId, lot.MrnNumber, lot.CguEngagedAmount), cancellationToken).ConfigureAwait(false);
        return new ConfirmedMrnLotDto(lot.Id, lot.MrnNumber, lot.MrnItemNumber);
    }
}
