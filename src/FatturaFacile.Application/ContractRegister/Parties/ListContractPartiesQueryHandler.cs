// <copyright file="ListContractPartiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Handles <see cref="ListContractPartiesQuery"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="parties">The parties.</param>
/// <param name="names">The name resolver.</param>
public sealed class ListContractPartiesQueryHandler(ContractRegisterBook book, IRepository<ContractParty> parties, ContractPartyNames names)
    : IRequestHandler<ListContractPartiesQuery, IReadOnlyList<ContractPartyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractPartyDto>> Handle(ListContractPartiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractPartyDto>> HandleCoreAsync(ListContractPartiesQuery query, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var rows = await parties.ListAsync(p => p.ContractKind == query.Kind && p.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var views = new List<ContractPartyDto>(rows.Count);
        foreach (var party in rows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id))
        {
            views.Add(await names.PresentAsync(party, cancellationToken).ConfigureAwait(false));
        }

        return views;
    }
}
