// <copyright file="ListRmaPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Handles <see cref="ListRmaPoliciesQuery"/>: the policy of the whole company first, then the ones of the legal entities.
/// </summary>
/// <param name="policies">The policies.</param>
public sealed class ListRmaPoliciesQueryHandler(IRepository<RmaPolicy> policies) : IRequestHandler<ListRmaPoliciesQuery, IReadOnlyList<RmaPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RmaPolicyDto>> Handle(ListRmaPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<RmaPolicyDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.LegalEntityId).ThenBy(p => p.Id).Select(RmaPolicyDto.From)];
    }
}
