// <copyright file="ListStampRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Handles <see cref="ListStampRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListStampRulesQueryHandler(IRepository<PortfolioStampRule> rules, IMapper mapper) : IRequestHandler<ListStampRulesQuery, IReadOnlyList<StampRuleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<StampRuleDto>> Handle(ListStampRulesQuery request, CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(r => r.Country, StringComparer.Ordinal).ThenBy(r => r.EffectType, StringComparer.Ordinal).Select(mapper.Map<StampRuleDto>)];
    }
}
