// <copyright file="ListCrmEngagementRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ListCrmEngagementRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
public sealed class ListCrmEngagementRulesQueryHandler(IRepository<CrmLeadScoringRule> rules)
    : IRequestHandler<ListCrmEngagementRulesQuery, IReadOnlyList<CrmEngagementRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmEngagementRuleDto>> Handle(ListCrmEngagementRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CrmEngagementRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(r => r.Category == null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(r => r.Sequence).ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase).Select(CrmEngagementRuleDto.From)];
    }
}
