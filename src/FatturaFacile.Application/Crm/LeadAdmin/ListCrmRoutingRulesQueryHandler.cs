// <copyright file="ListCrmRoutingRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ListCrmRoutingRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
public sealed class ListCrmRoutingRulesQueryHandler(IRepository<CrmLeadRoutingRule> rules)
    : IRequestHandler<ListCrmRoutingRulesQuery, IReadOnlyList<CrmRoutingRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmRoutingRuleDto>> Handle(ListCrmRoutingRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmRoutingRuleDto>> HandleCoreAsync(ListCrmRoutingRulesQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = await rules.ListAsync(r => id == null || r.Id == id, cancellationToken).ConfigureAwait(false);
        return id is { } key && found.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmLeadRoutingRule), key)
            : [.. found.OrderBy(r => r.Priority).ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase).Select(CrmRoutingRuleDto.From)];
    }
}
