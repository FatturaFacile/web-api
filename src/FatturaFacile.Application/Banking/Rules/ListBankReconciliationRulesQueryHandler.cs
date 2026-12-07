// <copyright file="ListBankReconciliationRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Handles <see cref="ListBankReconciliationRulesQuery"/>: the rules by priority, then by name.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBankReconciliationRulesQueryHandler(IRepository<BankReconciliationRule> rules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBankReconciliationRulesQuery, GridResult<BankReconciliationRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BankReconciliationRuleDto>> Handle(ListBankReconciliationRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            rules.Query().OrderBy(r => r.Priority).ThenBy(r => r.Name).ThenBy(r => r.Id),
            BankReconciliationRuleListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<BankReconciliationRuleDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
