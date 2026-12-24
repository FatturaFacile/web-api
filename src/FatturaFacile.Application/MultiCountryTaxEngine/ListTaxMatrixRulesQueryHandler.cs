// <copyright file="ListTaxMatrixRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="ListTaxMatrixRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxMatrixRulesQueryHandler(IRepository<TaxMatrixRule> rules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTaxMatrixRulesQuery, GridResult<TaxMatrixRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxMatrixRuleDto>> Handle(ListTaxMatrixRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaxMatrixRuleDto>> HandleCoreAsync(ListTaxMatrixRulesQuery request, CancellationToken cancellationToken)
    {
        var ordered = rules.Query().Where(r => r.IsActive).OrderBy(r => r.Priority).ThenBy(r => r.RuleCode).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, MultiCountryTaxListings.Rules, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TaxMatrixRuleDto>);
    }
}
