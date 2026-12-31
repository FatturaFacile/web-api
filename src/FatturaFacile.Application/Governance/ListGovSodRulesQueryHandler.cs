// <copyright file="ListGovSodRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovSodRulesQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGovSodRulesQueryHandler(GovernanceAccess access, IRepository<GovSodRule> rules, IMapper mapper) : IRequestHandler<ListGovSodRulesQuery, IReadOnlyList<GovSodRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GovSodRuleDto>> Handle(ListGovSodRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GovSodRuleDto>> HandleCoreAsync(ListGovSodRulesQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        IEnumerable<GovSodRule> matching = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrEmpty(request.Severity))
        {
            matching = matching.Where(r => string.Equals(r.Severity, request.Severity, StringComparison.Ordinal));
        }

        if (!string.IsNullOrEmpty(request.IsActive))
        {
            var active = string.Equals(request.IsActive, "1", StringComparison.Ordinal) || (bool.TryParse(request.IsActive, out var flag) && flag);
            matching = matching.Where(r => r.IsActive == active);
        }

        return mapper.Map<List<GovSodRuleDto>>(matching.OrderBy(r => r.Code, StringComparer.Ordinal).ToList());
    }
}
