// <copyright file="ListAllocationRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="ListAllocationRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAllocationRulesQueryHandler(IRepository<CostAllocationRule> rules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListAllocationRulesQuery, GridResult<AllocationRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AllocationRuleDto>> Handle(ListAllocationRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AllocationRuleDto>> HandleCoreAsync(ListAllocationRulesQuery request, CancellationToken cancellationToken)
    {
        var selection = rules.Query().OrderBy(r => r.StepOrder).ThenBy(r => r.Name);
        var result = await gridQuery.ExecuteAsync(selection, AllocationListing.Rules, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<AllocationRuleDto>);
    }
}
