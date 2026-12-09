// <copyright file="IPpeSerialRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Reads the serial codes ever registered by the active tenant, deleted items included.
/// </summary>
public interface IPpeSerialRegistry
{
    /// <summary>Gets the serial codes that start with a text.</summary>
    /// <param name="start">The start of the codes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial codes.</returns>
    public Task<IReadOnlyList<string>> StartingWithAsync(string start, CancellationToken cancellationToken);
}
