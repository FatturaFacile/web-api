// <copyright file="ListCrmScoringRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ListCrmScoringRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
public sealed class ListCrmScoringRulesQueryHandler(IRepository<CrmLeadScoringRule> rules)
    : IRequestHandler<ListCrmScoringRulesQuery, IReadOnlyList<CrmScoringRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmScoringRuleDto>> Handle(ListCrmScoringRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmScoringRuleDto>> HandleCoreAsync(ListCrmScoringRulesQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = await rules.ListAsync(r => r.Category != null && (id == null || r.Id == id), cancellationToken).ConfigureAwait(false);
        return id is { } key && found.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmLeadScoringRule), key)
            : [.. found.OrderBy(r => r.Category, StringComparer.Ordinal).ThenBy(r => r.Code, StringComparer.Ordinal).Select(CrmScoringRuleDto.From)];
    }
}
