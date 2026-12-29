// <copyright file="ListChildcareSubsidyRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareSubsidyRulesQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareSubsidyRulesQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareSubsidyRule> rules,
    IMapper mapper)
    : IRequestHandler<ListChildcareSubsidyRulesQuery, IReadOnlyList<ChildcareSubsidyRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareSubsidyRuleDto>> Handle(ListChildcareSubsidyRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareSubsidyRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        var all = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(r => r.Canton, StringComparer.Ordinal).ThenByDescending(r => r.ValidFrom).Select(mapper.Map<ChildcareSubsidyRuleDto>)];
    }
}
