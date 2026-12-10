// <copyright file="TestRoutingPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiOrchestrator.Common;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Handles <see cref="TestRoutingPolicyCommand"/>.
/// </summary>
/// <param name="catalogue">The routing rules.</param>
/// <param name="probe">The connection test of the providers.</param>
/// <param name="vault">The vault that protects the key.</param>
public sealed class TestRoutingPolicyCommandHandler(RoutingPolicyCatalogue catalogue, IRoutingProbe probe, RoutingKeyVault vault)
    : IRequestHandler<TestRoutingPolicyCommand, RoutingTestDto>
{
    /// <summary>The name of the primary route in the result.</summary>
    public const string Primary = "primary";

    /// <summary>The name of the fallback route in the result.</summary>
    public const string Fallback = "fallback";

    /// <inheritdoc/>
    public Task<RoutingTestDto> Handle(TestRoutingPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<RoutingTestDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var key = vault.Open(rule.EncryptedApiKey);
        var results = new List<RoutingProbeResultDto> { await ProbeAsync(Primary, SovereignRouter.PrimaryRoute(rule), key, cancellationToken).ConfigureAwait(false) };
        if (rule.FallbackProvider is not null)
        {
            results.Add(await ProbeAsync(Fallback, SovereignRouter.FallbackRoute(rule), key, cancellationToken).ConfigureAwait(false));
        }

        return new RoutingTestDto(results.TrueForAll(r => r.Ok), results);
    }

    private async Task<RoutingProbeResultDto> ProbeAsync(string which, ResolvedRoute route, string? key, CancellationToken cancellationToken)
    {
        var outcome = await probe.ProbeAsync(route, key, cancellationToken).ConfigureAwait(false);
        return new RoutingProbeResultDto(which, outcome.Ok, route.Provider, route.Model, outcome.Ok ? outcome.LatencyMs : null, outcome.Ok ? null : outcome.Error);
    }
}
