// <copyright file="IDatabaseInitializer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Prepares the database at startup: schema (according to <see cref="PersistenceOptions.Initialization"/>) and seeders.
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>
    /// Prepares the schema and runs the seeders.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the database is ready.</returns>
    public Task InitializeAsync(CancellationToken cancellationToken = default);
}
