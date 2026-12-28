// <copyright file="UpdateProfilerSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="UpdateProfilerSettingsCommand"/>.</summary>
/// <param name="settings">The thresholds.</param>
public sealed class UpdateProfilerSettingsCommandHandler(ProfilerSettingsStore settings) : IRequestHandler<UpdateProfilerSettingsCommand, ProfilerSettings>
{
    /// <inheritdoc/>
    public Task<ProfilerSettings> Handle(UpdateProfilerSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProfilerSettings> HandleCoreAsync(UpdateProfilerSettingsCommand request, CancellationToken cancellationToken)
    {
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var changed = current with
        {
            SlowQueryThresholdMs = request.SlowQueryThresholdMs ?? current.SlowQueryThresholdMs,
            NPlusOneThreshold = request.NPlusOneThreshold ?? current.NPlusOneThreshold,
            ExplainEnabled = request.ExplainEnabled ?? current.ExplainEnabled,
            AlertEndpointP95Ms = request.AlertEndpointP95Ms ?? current.AlertEndpointP95Ms,
            AlertTenantSharePct = request.AlertTenantSharePct ?? current.AlertTenantSharePct,
            AlertConnectorLatencyMs = request.AlertConnectorLatencyMs ?? current.AlertConnectorLatencyMs,
            RetentionDays = request.RetentionDays ?? current.RetentionDays,
        };
        await settings.SaveAsync(changed, cancellationToken).ConfigureAwait(false);
        return changed;
    }
}
