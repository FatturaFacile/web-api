// <copyright file="ListCrmPricingRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="ListCrmPricingRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
public sealed class ListCrmPricingRulesQueryHandler(
    IRepository<CrmPricingRule> rules)
    : IRequestHandler<ListCrmPricingRulesQuery, IReadOnlyList<CrmPricingRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmPricingRuleDto>> Handle(ListCrmPricingRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmPricingRuleDto>> HandleCoreAsync(ListCrmPricingRulesQuery request, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(r => request.Id is null || r.Id == request.Id)
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.DiscountPercent)
            .ToList();
        return request.Id is { } id && wanted.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmPricingRule), id)
            : [.. wanted.Select(CrmPricingRuleDto.From)];
    }
}
