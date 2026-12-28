// <copyright file="GetProfilerSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetProfilerSettingsQuery"/>.</summary>
/// <param name="settings">The thresholds.</param>
public sealed class GetProfilerSettingsQueryHandler(ProfilerSettingsStore settings) : IRequestHandler<GetProfilerSettingsQuery, ProfilerSettings>
{
    /// <inheritdoc/>
    public Task<ProfilerSettings> Handle(GetProfilerSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private Task<ProfilerSettings> HandleCoreAsync(CancellationToken cancellationToken) => settings.GetAsync(cancellationToken);
}
