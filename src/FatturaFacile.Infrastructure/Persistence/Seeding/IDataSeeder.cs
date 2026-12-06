// <copyright file="IDataSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// A seeder of reference data. Seeders run in ascending <see cref="Order"/>, in a global (system) tenant scope, and
/// must be idempotent: running them again changes nothing that is already in place.
/// </summary>
public interface IDataSeeder
{
    /// <summary>
    /// Gets the execution order.
    /// </summary>
    public int Order { get; }

    /// <summary>
    /// Seeds the data.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the data is seeded.</returns>
    public Task SeedAsync(CancellationToken cancellationToken);
}
