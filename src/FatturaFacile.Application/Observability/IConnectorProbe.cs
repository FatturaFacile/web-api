// <copyright file="IConnectorProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Calls an institutional connector.</summary>
public interface IConnectorProbe
{
    /// <summary>Probes a connector; failures are returned, not raised.</summary>
    /// <param name="connector">The connector.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<ProbeResult> ProbeAsync(ConnectorDefinition connector, CancellationToken cancellationToken);
}
