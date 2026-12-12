// <copyright file="IPackingScaleClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Reads the line a network scale sends over TCP (the port of the Laravel "PackingScaleService::fromNetwork" socket).
/// </summary>
public interface IPackingScaleClient
{
    /// <summary>
    /// Connects to a scale and reads the first line it sends.
    /// </summary>
    /// <param name="endpoint">The "host:port" of the scale.</param>
    /// <param name="timeout">How long to wait for the connection and for the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line, or null when the scale cannot be reached or sends nothing.</returns>
    public Task<string?> ReadLineAsync(string endpoint, TimeSpan timeout, CancellationToken cancellationToken);
}
