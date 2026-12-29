// <copyright file="TemplateDatabaseInitializer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Creates the schema and runs the seeders once per host configuration, then copies the resulting database into every
/// further host with that configuration. Building it again for each of the hundreds of hosts took most of the test run.
/// </summary>
/// <param name="services">The provider of the scope the initialization runs in.</param>
/// <param name="database">The open connection to the database of the host.</param>
/// <param name="templateKey">Identifies the configuration: hosts with the same key get the same data.</param>
internal sealed class TemplateDatabaseInitializer(IServiceProvider services, SqliteConnection database, string templateKey)
    : IDatabaseInitializer
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Gates = new(StringComparer.Ordinal);

    /// <summary>Templates live on disk, so that they do not add to the memory of the test process.</summary>
    private static readonly string Folder = Directory.CreateTempSubdirectory("fatturafacile-tests-templates-").FullName;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        // A derived host shares the database of its parent: initialize it as the application would
        if (!IsEmpty())
        {
            await RunInitializerAsync(cancellationToken);
            return;
        }

        var path = Path.Combine(Folder, templateKey + ".db");
        var gate = Gates.GetOrAdd(templateKey, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(path))
            {
                await RunInitializerAsync(cancellationToken);
                Save(path);
                return;
            }
        }
        finally
        {
            gate.Release();
        }

        await using var template = Open(path);
        template.BackupDatabase(database);
    }

    /// <summary>Opens a file without pooling: it must be released when the connection closes, to be renamed.</summary>
    /// <param name="path">The database file.</param>
    /// <returns>The open connection.</returns>
    private static SqliteConnection Open(string path)
    {
        var connection = new SqliteConnection($"Data Source={path};Pooling=False");
        connection.Open();
        return connection;
    }

    private bool IsEmpty()
    {
        using var command = database.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master";
        return (long)command.ExecuteScalar()! == 0;
    }

    private async Task RunInitializerAsync(CancellationToken cancellationToken)
    {
        await ActivatorUtilities.CreateInstance<DatabaseInitializer>(services).InitializeAsync(cancellationToken);

        // The demo users work in Italian, while the tests read the messages of the API in English
        _ = await services.GetRequiredService<ApplicationDbContext>().Users
            .IgnoreQueryFilters()
            .Where(user => user.Locale == "it")
            .ExecuteUpdateAsync(users => users.SetProperty(user => user.Locale, "en"), cancellationToken);
    }

    private void Save(string path)
    {
        // Written aside and renamed, so that a failed copy never leaves a partial template behind
        var partial = path + ".partial";
        using (var target = Open(partial))
        {
            database.BackupDatabase(target);
        }

        File.Move(partial, path, overwrite: true);
    }
}
