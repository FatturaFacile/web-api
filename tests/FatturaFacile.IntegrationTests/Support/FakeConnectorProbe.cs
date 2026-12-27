// <copyright file="FakeConnectorProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Answers probes without network access.</summary>
public sealed class FakeConnectorProbe : IConnectorProbe
{
    /// <summary>Gets or sets a value indicating whether the services answer.</summary>
    public bool Up { get; set; } = true;

    /// <inheritdoc/>
    public Task<ProbeResult> ProbeAsync(ConnectorDefinition connector, CancellationToken cancellationToken) =>
        Task.FromResult(Up ? new ProbeResult(Ok: true, 200, 12, 90, TlsValid: true) : new ProbeResult(Ok: false, 503, 30, Error: "HTTP 503"));
}
