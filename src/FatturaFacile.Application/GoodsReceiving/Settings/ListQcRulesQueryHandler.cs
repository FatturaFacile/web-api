// <copyright file="ListQcRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="ListQcRulesQuery"/> (Laravel "GoodsReceivingSettingsService::qcRules").
/// </summary>
/// <param name="rules">The quality-control protocols.</param>
/// <param name="scopes">The scope labels.</param>
public sealed class ListQcRulesQueryHandler(IRepository<GoodsReceivingQcRule> rules, ScopeDirectory scopes)
    : IRequestHandler<ListQcRulesQuery, IReadOnlyList<QcRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<QcRuleDto>> Handle(ListQcRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<QcRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = (await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.ScopeType, StringComparer.Ordinal)
            .ThenBy(r => r.CreatedAt)
            .ToList();
        var labels = await scopes.LabelsAsync([.. rows.Select(r => (r.ScopeType, (Guid?)r.ScopeId))], cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => SaveQcRuleCommandHandler.Present(r, labels))];
    }
}
