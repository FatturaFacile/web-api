// <copyright file="ListRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Handles <see cref="ListRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRulesQueryHandler(IRepository<AnalyticalDerivationRule> rules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRulesQuery, GridResult<DerivationRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DerivationRuleDto>> Handle(ListRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DerivationRuleDto>> HandleCoreAsync(ListRulesQuery request, CancellationToken cancellationToken)
    {
        var selection = rules.Query().OrderBy(r => r.Priority).ThenBy(r => r.Name);
        var result = await gridQuery.ExecuteAsync(selection, RuleListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DerivationRuleDto>);
    }
}
