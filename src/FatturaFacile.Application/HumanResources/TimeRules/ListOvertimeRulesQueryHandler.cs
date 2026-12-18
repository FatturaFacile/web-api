// <copyright file="ListOvertimeRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="ListOvertimeRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOvertimeRulesQueryHandler(IRepository<OvertimeRule> rules, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListOvertimeRulesQuery, GridResult<OvertimeRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OvertimeRuleDto>> Handle(ListOvertimeRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OvertimeRuleDto>> HandleCoreAsync(ListOvertimeRulesQuery request, CancellationToken cancellationToken)
    {
        var query = rules.Query().OrderBy(x => x.Basis).ThenBy(x => x.ThresholdMinutes).ThenBy(x => x.Code);
        var result = await gridQuery.ExecuteAsync(query, OvertimeRuleListing.Rules, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<OvertimeRuleDto>);
    }
}
