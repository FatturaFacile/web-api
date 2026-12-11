// <copyright file="GetContractVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Handles <see cref="GetContractVersionQuery"/>.
/// </summary>
/// <param name="versions">The document versions.</param>
public sealed class GetContractVersionQueryHandler(IRepository<ContractDocumentVersion> versions)
    : IRequestHandler<GetContractVersionQuery, ContractDocumentVersionDto>
{
    /// <inheritdoc/>
    public Task<ContractDocumentVersionDto> Handle(GetContractVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDocumentVersionDto> HandleCoreAsync(GetContractVersionQuery query, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.VersionNotFound();
        return ContractAuthoringPresenter.PresentVersion(version);
    }
}
