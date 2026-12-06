// <copyright file="ListToleranceRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="ListToleranceRulesQuery"/>.
/// </summary>
/// <param name="rules">The tolerance rules.</param>
public sealed class ListToleranceRulesQueryHandler(IRepository<InvoiceMatchToleranceRule> rules)
    : IRequestHandler<ListToleranceRulesQuery, IReadOnlyList<InvoiceMatchToleranceRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InvoiceMatchToleranceRuleDto>> Handle(ListToleranceRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<InvoiceMatchToleranceRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderByDescending(r => ToleranceScopes.Specificity(r.Scope))
                .ThenBy(r => r.Priority)
                .ThenBy(r => r.Name, StringComparer.Ordinal)
                .Select(InvoiceMatchPresenter.MapRule),
        ];
    }
}
