// <copyright file="ConfigureRoutingPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Handles <see cref="ConfigureRoutingPolicyCommand"/> (Laravel "ConfigureTenantAiRoutingPolicyHandler"): saves the routing of one
/// capability. A new policy inherits the budget and the residency of its siblings.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="vault">The key vault.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfigureRoutingPolicyCommandHandler(
    IRepository<TenantAiProviderRouting> policies,
    RoutingKeyVault vault,
    RoutingPolicyPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfigureRoutingPolicyCommand, RoutingPolicyDto>
{
    /// <inheritdoc/>
    public Task<RoutingPolicyDto> Handle(ConfigureRoutingPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? StoredEndpoint(string provider, string? configured)
    {
        var trimmed = ConfigureRoutingPolicyRules.Text(configured)?.TrimEnd('/');
        var isDefault = OrchestratorProviders.IsCloud(provider) && string.Equals(trimmed, OrchestratorProviders.DefaultEndpoint(provider), StringComparison.Ordinal);
        var empty = string.IsNullOrEmpty(trimmed);
        var local = OrchestratorProviders.IsLocal(provider);
        return (empty, local, isDefault) switch
        {
            (true, true, _) => OrchestratorProviders.DefaultEndpoint(provider),
            (true, false, _) => null,
            (false, _, true) => null,
            _ => trimmed,
        };
    }

    private async Task<RoutingPolicyDto> HandleCoreAsync(ConfigureRoutingPolicyCommand command, CancellationToken cancellationToken)
    {
        if (!TaskCapabilities.IsKnown(command.Capability))
        {
            throw AiOrchestratorErrors.PolicyMissing(command.Capability);
        }

        var all = await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var existing = all.FirstOrDefault(p => string.Equals(p.TaskCapability, command.Capability, StringComparison.Ordinal));
        ConfigureRoutingPolicyRules.Assert(command, existing);

        var primary = command.PrimaryProvider.Value!;
        var model = command.ModelIdentifier.Value!.Trim();
        var fallback = ConfigureRoutingPolicyRules.Text(command.FallbackProvider.Value);
        var policy = existing ?? RoutingPolicyBootstrapper.Create(command.Capability, all.Count > 0 ? all[0] : null);
        var keptKey = existing is not null && string.Equals(existing.PrimaryProvider, primary, StringComparison.Ordinal) ? existing.EncryptedApiKey : null;
        var keptFallbackKey = existing is not null && string.Equals(existing.FallbackProvider, fallback, StringComparison.Ordinal) ? existing.FallbackEncryptedApiKey : null;

        policy.PrimaryProvider = primary;
        policy.ModelIdentifier = model;
        policy.EndpointBaseUrl = StoredEndpoint(primary, command.EndpointBaseUrl.Value);
        policy.EncryptedApiKey = Key(command.ApiKey.Value, command.RemoveApiKey.Or(fallback: false) == true, keptKey);
        policy.FallbackProvider = fallback;
        policy.FallbackModelIdentifier = fallback is null ? null : ConfigureRoutingPolicyRules.Text(command.FallbackModelIdentifier.Value) ?? model;
        policy.FallbackEndpointBaseUrl = fallback is null ? null : StoredEndpoint(fallback, command.FallbackEndpointBaseUrl.Value);
        policy.FallbackEncryptedApiKey = fallback is null ? null : Key(command.FallbackApiKey.Value, command.RemoveFallbackApiKey.Or(fallback: false) == true, keptFallbackKey);
        policy.DataResidencyMode = command.DataResidencyMode.Value!;
        policy.EnablePiiScrubbingBeforeCloudCall = command.EnablePiiScrubbingBeforeCloudCall.Or(fallback: true) != false;
        policy.IsActive = command.IsActive.Or(fallback: true) != false;
        if (existing is null)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(policy);
    }

    private string? Key(string? given, bool remove, string? kept)
    {
        return (remove, string.IsNullOrEmpty(given)) switch
        {
            (true, _) => null,
            (false, true) => kept,
            _ => vault.Protect(given!),
        };
    }
}
