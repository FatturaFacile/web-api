// <copyright file="OpenContractRoundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Handles <see cref="OpenContractRoundCommand"/>: a contract has one open round at a time and the numbers grow by one. The
/// numbering has no transaction lock; the unique index on the number rejects a collision.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="rounds">The negotiation rounds.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenContractRoundCommandHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractNegotiationRound> rounds,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<OpenContractRoundCommand, ContractRoundDto>
{
    /// <inheritdoc/>
    public Task<ContractRoundDto> Handle(OpenContractRoundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractRoundDto> HandleCoreAsync(OpenContractRoundCommand command, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var kind = command.Kind;
        var contractId = command.ContractId;
        var existing = await rounds.ListAsync(r => r.ContractKind == kind && r.ContractId == contractId, cancellationToken).ConfigureAwait(false);
        if (existing.Any(r => r.IsOpen))
        {
            throw ContractAuthoringErrors.RoundOpen();
        }

        var round = new ContractNegotiationRound(kind, contractId, (existing.Count == 0 ? 0 : existing.Max(r => r.RoundNo)) + 1, command.Summary, currentUser.UserId);
        await rounds.AddAsync(round, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentRound(round);
    }
}
