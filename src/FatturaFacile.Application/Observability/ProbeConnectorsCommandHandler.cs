// <copyright file="ProbeConnectorsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ProbeConnectorsCommand"/>.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="probe">The probe.</param>
/// <param name="connectors">The connectors.</param>
public sealed class ProbeConnectorsCommandHandler(ConnectorCatalog catalog, IConnectorProbe probe, ConnectorStatusService connectors) : IRequestHandler<ProbeConnectorsCommand, IReadOnlyList<ConnectorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConnectorDto>> Handle(ProbeConnectorsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConnectorDto>> HandleCoreAsync(ProbeConnectorsCommand request, CancellationToken cancellationToken)
    {
        var targets = catalog.All.Where(c => string.IsNullOrEmpty(request.Key) || string.Equals(c.Key, request.Key, StringComparison.Ordinal)).ToList();
        var outcomes = await Task.WhenAll(targets.Select(c => probe.ProbeAsync(c, cancellationToken))).ConfigureAwait(false);
        var result = new List<ConnectorDto>();
        for (var i = 0; i < targets.Count; i++)
        {
            await connectors.RecordAsync(targets[i].Key, outcomes[i], cancellationToken).ConfigureAwait(false);
            result.Add(await connectors.ViewAsync(targets[i], forAdministrator: true, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }
}
