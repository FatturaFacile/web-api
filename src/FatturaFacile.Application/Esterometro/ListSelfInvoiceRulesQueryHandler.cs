// <copyright file="ListSelfInvoiceRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="ListSelfInvoiceRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSelfInvoiceRulesQueryHandler(IRepository<SelfInvoiceClassificationRule> rules, IMapper mapper)
    : IRequestHandler<ListSelfInvoiceRulesQuery, IReadOnlyList<SelfInvoiceRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SelfInvoiceRuleDto>> Handle(ListSelfInvoiceRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SelfInvoiceRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(r => r.TenantId is null ? 1 : 0).ThenBy(r => r.Priority).ThenBy(r => r.Code, StringComparer.Ordinal).Select(mapper.Map<SelfInvoiceRuleDto>)];
    }
}
