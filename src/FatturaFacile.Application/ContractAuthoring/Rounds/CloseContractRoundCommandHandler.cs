// <copyright file="CloseContractRoundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Handles <see cref="CloseContractRoundCommand"/>: a round that is closed already cannot be closed again.
/// </summary>
/// <param name="rounds">The negotiation rounds.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseContractRoundCommandHandler(
    IRepository<ContractNegotiationRound> rounds,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseContractRoundCommand, ContractRoundDto>
{
    /// <inheritdoc/>
    public Task<ContractRoundDto> Handle(CloseContractRoundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractRoundDto> HandleCoreAsync(CloseContractRoundCommand command, CancellationToken cancellationToken)
    {
        var round = await rounds.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.RoundNotFound();
        if (!round.IsOpen)
        {
            throw ContractAuthoringErrors.RoundClosed();
        }

        round.Close(command.Outcome!, command.Summary, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        rounds.Update(round);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentRound(round);
    }
}
