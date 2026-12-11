// <copyright file="ListContractSignatureRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="ListContractSignatureRequestsQuery"/>: the contract must exist in the company.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
public sealed class ListContractSignatureRequestsQueryHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers) : IRequestHandler<ListContractSignatureRequestsQuery, IReadOnlyList<ContractSignatureRequestDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractSignatureRequestDto>> Handle(ListContractSignatureRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractSignatureRequestDto>> HandleCoreAsync(ListContractSignatureRequestsQuery query, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var kind = query.Kind;
        var contractId = query.ContractId;
        var rows = await requests.ListAsync(r => r.ContractKind == kind && r.ContractId == contractId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(r => r.Id).ToList();
        var people = (await signers.ListAsync(s => ids.Contains(s.RequestId), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.RequestId);
        return [.. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Select(r => ContractAuthoringPresenter.PresentSignatureRequest(r, people[r.Id], events: null))];
    }
}
