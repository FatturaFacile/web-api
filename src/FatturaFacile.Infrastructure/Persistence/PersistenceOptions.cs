// <copyright file="PersistenceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// Settings of the persistence (configuration section "Persistence").
/// </summary>
public sealed class PersistenceOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Persistence";

    /// <summary>
    /// Gets or sets the database engine.
    /// </summary>
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.Sqlite;

    /// <summary>
    /// Gets or sets the connection string.
    /// </summary>
    public string ConnectionString { get; set; } = "Data Source=fatturafacile.db";

    /// <summary>
    /// Gets or sets how the schema is prepared at startup.
    /// </summary>
    public DatabaseInitializationMode Initialization { get; set; } = DatabaseInitializationMode.EnsureCreated;

    /// <summary>
    /// Gets or sets a value indicating whether the development data (demo tenant, company, branch and administrator)
    /// is seeded. Never enable it in production.
    /// </summary>
    public bool SeedDevelopmentData { get; set; }

    /// <summary>
    /// Gets or sets the development administrator seeded with the development data.
    /// </summary>
    public DevelopmentAdminOptions DevelopmentAdmin { get; set; } = new();
}
