// <copyright file="ListRoutingPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="ListRoutingPoliciesQuery"/>.
/// </summary>
/// <param name="policies">The policy of the company: the first read adds its baseline rules.</param>
/// <param name="rules">The routing rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListRoutingPoliciesQueryHandler(AiPolicyProvider policies, IRepository<TenantLlmRoutingPolicy> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<ListRoutingPoliciesQuery, IReadOnlyList<RoutingPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RoutingPolicyDto>> Handle(ListRoutingPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RoutingPolicyDto>> HandleCoreAsync(ListRoutingPoliciesQuery request, CancellationToken cancellationToken)
    {
        _ = await policies.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var all = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var narrowed = all.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(request.DataSensitivityClass))
        {
            narrowed = narrowed.Where(r => string.Equals(r.DataSensitivityClass, request.DataSensitivityClass, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(request.FeatureModule))
        {
            narrowed = narrowed.Where(r => string.Equals(r.FeatureModule, request.FeatureModule, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(request.IsActive) && AuditLogFilter.TryParseFlag(request.IsActive, out var active))
        {
            narrowed = narrowed.Where(r => r.IsActive == active);
        }

        return [.. narrowed.OrderBy(r => r.DataSensitivityClass, StringComparer.Ordinal).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(RoutingPolicyDto.From)];
    }
}
