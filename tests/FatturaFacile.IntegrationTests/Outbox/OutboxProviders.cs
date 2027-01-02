// <copyright file="OutboxProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>
/// The databases the outbox tests run on. SQLite always; PostgreSQL too when <see cref="PostgreSqlVariable"/> holds the
/// connection string of a server whose user may create databases, as in the "PostgreSQL migrations" job of CI.
/// </summary>
public static class OutboxProviders
{
    public const string Sqlite = "Sqlite";

    public const string PostgreSql = "PostgreSql";

    public const string PostgreSqlVariable = "FATTURAFACILE_TEST_POSTGRESQL";

    /// <summary>The variable that names a database of the server with every migration applied, which a test database copies.</summary>
    public const string PostgreSqlTemplateVariable = "FATTURAFACILE_TEST_POSTGRESQL_TEMPLATE";

    public static TheoryData<string> All
    {
        get
        {
            var providers = new TheoryData<string> { Sqlite };
            if (!string.IsNullOrWhiteSpace(PostgreSqlServer))
            {
                providers.Add(PostgreSql);
            }

            return providers;
        }
    }

    public static string? PostgreSqlServer => Environment.GetEnvironmentVariable(PostgreSqlVariable);

    public static string? PostgreSqlTemplate => Environment.GetEnvironmentVariable(PostgreSqlTemplateVariable);
}
