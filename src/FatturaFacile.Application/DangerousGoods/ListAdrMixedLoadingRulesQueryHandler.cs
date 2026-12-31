// <copyright file="ListAdrMixedLoadingRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the rules.</summary>
/// <param name="rules">The rules dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListAdrMixedLoadingRulesQueryHandler(
    IRepository<AdrMixedLoadingRule> rules,
    IMapper mapper)
    : IRequestHandler<ListAdrMixedLoadingRulesQuery, IReadOnlyList<AdrMixedLoadingRuleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AdrMixedLoadingRuleDto>> Handle(ListAdrMixedLoadingRulesQuery request, CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<AdrMixedLoadingRuleDto>>(found.OrderBy(r => r.ClassA, StringComparer.Ordinal).ThenBy(r => r.ClassB, StringComparer.Ordinal).ToList());
    }
}
