// <copyright file="SetResidencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Residency;

/// <summary>
/// Handles <see cref="SetResidencyCommand"/> (Laravel "SetTenantAiDataResidencyHandler"): the mode is refused while a capability
/// still uses a provider it does not allow.
/// </summary>
/// <param name="bootstrapper">The policy bootstrapper.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetResidencyCommandHandler(
    RoutingPolicyBootstrapper bootstrapper,
    RoutingPolicyPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetResidencyCommand, IReadOnlyList<RoutingPolicyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RoutingPolicyDto>> Handle(SetResidencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.DataResidencyMode.Value!, cancellationToken);
    }

    private async Task<IReadOnlyList<RoutingPolicyDto>> HandleCoreAsync(string mode, CancellationToken cancellationToken)
    {
        var all = await bootstrapper.EnsureAllAsync(cancellationToken).ConfigureAwait(false);
        var conflicts = all
            .Where(p => !DataResidencyModes.Allows(mode, p.PrimaryProvider, p.EndpointBaseUrl)
                || (p.FallbackProvider is not null && !DataResidencyModes.Allows(mode, p.FallbackProvider, p.FallbackEndpointBaseUrl)))
            .Select(p => p.TaskCapability)
            .ToList();
        if (conflicts.Count > 0)
        {
            throw AiOrchestratorErrors.Conflicts(mode, string.Join(", ", conflicts));
        }

        foreach (var policy in all)
        {
            policy.DataResidencyMode = mode;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(all);
    }
}
