// <copyright file="ListDiscountPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Handles <see cref="ListDiscountPoliciesQuery"/>.
/// </summary>
/// <param name="policies">The discount policy repository.</param>
/// <param name="rules">The rule repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDiscountPoliciesQueryHandler(
    IRepository<DiscountPolicy> policies,
    IRepository<DiscountPolicyRule> rules,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListDiscountPoliciesQuery, IReadOnlyList<DiscountPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DiscountPolicyDto>> Handle(ListDiscountPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DiscountPolicyDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var ordered = await executor
            .ToListAsync(policies.Query().OrderBy(p => p.Priority).ThenBy(p => p.Code), cancellationToken)
            .ConfigureAwait(false);
        var ids = ordered.Select(p => p.Id).ToList();
        var children = (await rules.ListAsync(r => ids.Contains(r.DiscountPolicyId), cancellationToken).ConfigureAwait(false))
            .ToLookup(r => r.DiscountPolicyId);
        return [.. ordered.Select(policy => DiscountPolicyProjection.Assemble(mapper, policy, children[policy.Id]))];
    }
}
