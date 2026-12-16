// <copyright file="ListCoProductRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Handles <see cref="ListCoProductRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCoProductRulesQueryHandler(IRepository<CoProductAllocationRule> rules, IMapper mapper)
    : IRequestHandler<ListCoProductRulesQuery, IReadOnlyList<CoProductRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CoProductRuleDto>> Handle(ListCoProductRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CoProductRuleDto>> HandleCoreAsync(ListCoProductRulesQuery request, CancellationToken cancellationToken)
    {
        Guid? bomId = string.IsNullOrEmpty(request.BomId) ? null : Guid.Parse(request.BomId);
        var rows = await rules.ListAsync(r => bomId == null || r.BomId == bomId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.ProductType, StringComparer.Ordinal).ThenBy(r => r.Id).Select(mapper.Map<CoProductRuleDto>)];
    }
}
