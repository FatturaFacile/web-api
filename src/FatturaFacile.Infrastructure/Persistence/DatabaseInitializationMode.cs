// <copyright file="DatabaseInitializationMode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// How the database schema is prepared at startup.
/// </summary>
public enum DatabaseInitializationMode
{
    /// <summary>
    /// The schema is managed outside the application; only the seeders run.
    /// </summary>
    None = 0,

    /// <summary>
    /// The schema is created from the model when the database does not exist (local development and tests).
    /// </summary>
    EnsureCreated = 1,

    /// <summary>
    /// The pending EF Core migrations are applied.
    /// </summary>
    Migrate = 2,
}
