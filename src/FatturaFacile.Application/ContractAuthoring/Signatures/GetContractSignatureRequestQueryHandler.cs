// <copyright file="GetContractSignatureRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="GetContractSignatureRequestQuery"/>.
/// </summary>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="events">The audit trail.</param>
public sealed class GetContractSignatureRequestQueryHandler(
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IRepository<ContractSignatureEvent> events) : IRequestHandler<GetContractSignatureRequestQuery, ContractSignatureRequestDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureRequestDto> Handle(GetContractSignatureRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureRequestDto> HandleCoreAsync(GetContractSignatureRequestQuery query, CancellationToken cancellationToken)
    {
        var found = await requests.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.SignatureRequestNotFound();
        var requestId = found.Id;
        var people = await signers.ListAsync(s => s.RequestId == requestId, cancellationToken).ConfigureAwait(false);
        var trail = await events.ListAsync(e => e.RequestId == requestId, cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentSignatureRequest(found, people, trail);
    }
}
