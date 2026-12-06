// <copyright file="ListSupplierCostRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Handles <see cref="ListSupplierCostRulesQuery"/>.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSupplierCostRulesQueryHandler(IRepository<SupplierCostRule> rules, IMapper mapper)
    : IRequestHandler<ListSupplierCostRulesQuery, IReadOnlyList<SupplierCostRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierCostRuleDto>> Handle(ListSupplierCostRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierCostRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.SupplierId).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(mapper.Map<SupplierCostRuleDto>)];
    }
}
