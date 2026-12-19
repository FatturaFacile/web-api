// <copyright file="ListRetentionPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListRetentionPoliciesQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetentionPoliciesQueryHandler(IRepository<DmsRetentionPolicy> policies, IMapper mapper)
    : IRequestHandler<ListRetentionPoliciesQuery, IReadOnlyList<DmsRetentionPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsRetentionPolicyDto>> Handle(ListRetentionPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsRetentionPolicyDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.Id).Select(mapper.Map<DmsRetentionPolicyDto>)];
    }
}
