// <copyright file="ListContractRoundsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Handles <see cref="ListContractRoundsQuery"/>: the contract must exist in the company.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="rounds">The negotiation rounds.</param>
public sealed class ListContractRoundsQueryHandler(ContractAuthoringCatalogue catalogue, IRepository<ContractNegotiationRound> rounds)
    : IRequestHandler<ListContractRoundsQuery, IReadOnlyList<ContractRoundDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractRoundDto>> Handle(ListContractRoundsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractRoundDto>> HandleCoreAsync(ListContractRoundsQuery query, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var kind = query.Kind;
        var contractId = query.ContractId;
        var rows = await rounds.ListAsync(r => r.ContractKind == kind && r.ContractId == contractId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.RoundNo).Select(ContractAuthoringPresenter.PresentRound)];
    }
}
