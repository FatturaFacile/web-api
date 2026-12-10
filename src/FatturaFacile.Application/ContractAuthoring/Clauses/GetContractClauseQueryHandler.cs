// <copyright file="GetContractClauseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="GetContractClauseQuery"/>.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
public sealed class GetContractClauseQueryHandler(ContractAuthoringCatalogue catalogue) : IRequestHandler<GetContractClauseQuery, ContractClauseDto>
{
    /// <inheritdoc/>
    public Task<ContractClauseDto> Handle(GetContractClauseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractClauseDto> HandleCoreAsync(GetContractClauseQuery query, CancellationToken cancellationToken)
    {
        var clause = await catalogue.RequireClauseAsync(query.Id, cancellationToken).ConfigureAwait(false);
        return await catalogue.PresentDetailAsync(clause, cancellationToken).ConfigureAwait(false);
    }
}
