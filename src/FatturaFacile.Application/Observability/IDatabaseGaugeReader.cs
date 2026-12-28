// <copyright file="IDatabaseGaugeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Reads the health and saturation of the database.</summary>
public interface IDatabaseGaugeReader
{
    /// <summary>Probes the database; a failure is part of the result.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The gauges.</returns>
    public Task<DatabaseGauges> ReadAsync(CancellationToken cancellationToken);
}
