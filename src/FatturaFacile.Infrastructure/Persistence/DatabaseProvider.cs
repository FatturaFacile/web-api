// <copyright file="DatabaseProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// The supported database engines.
/// </summary>
public enum DatabaseProvider
{
    /// <summary>
    /// SQLite, for local development, tests and the offline WPF client.
    /// </summary>
    Sqlite = 0,

    /// <summary>
    /// PostgreSQL (Npgsql), for CI and production.
    /// </summary>
    PostgreSql = 1,
}
