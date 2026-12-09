// <copyright file="ListRoutingPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Handles <see cref="ListRoutingPoliciesQuery"/>.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListRoutingPoliciesQueryHandler(IRepository<TenantAiProviderRouting> policies, RoutingPolicyPresenter presenter)
    : IRequestHandler<ListRoutingPoliciesQuery, RoutingPoliciesOverviewDto>
{
    /// <inheritdoc/>
    public Task<RoutingPoliciesOverviewDto> Handle(ListRoutingPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<RoutingPoliciesOverviewDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stored = await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var present = stored.Select(p => p.TaskCapability).ToHashSet(StringComparer.Ordinal);
        return new RoutingPoliciesOverviewDto(
            presenter.Present(stored),
            TaskCapabilities.All,
            [.. TaskCapabilities.All.Where(c => !present.Contains(c))],
            RoutingPolicyPresenter.Catalogue(),
            DataResidencyModes.All,
            BudgetCurrencies.All);
    }
}
