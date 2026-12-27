// <copyright file="DatabaseGaugeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using System.Globalization;
using FatturaFacile.Application.Observability;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Observability;

/// <summary>Probes the database; PostgreSQL also tells how many connections are in use.</summary>
/// <param name="factory">The context factory.</param>
public sealed class DatabaseGaugeReader(IDbContextFactory<ApplicationDbContext> factory) : IDatabaseGaugeReader
{
    private const string Query = "SELECT (SELECT count(*) FROM pg_stat_activity), current_setting('max_connections'), "
        + "CASE WHEN blks_hit + blks_read = 0 THEN 1 ELSE blks_hit::float8 / (blks_hit + blks_read) END, pg_database_size(current_database()), deadlocks "
        + "FROM pg_stat_database WHERE datname = current_database()";

    /// <inheritdoc/>
    public async Task<DatabaseGauges> ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var context = await factory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
            await using (context.ConfigureAwait(false))
            {
                if (context.Database.ProviderName?.Contains("Npgsql", StringComparison.Ordinal) != true)
                {
                    return new DatabaseGauges(await context.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false), Connections: null, MaxConnections: null);
                }

                await context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
                await using var command = context.Database.GetDbConnection().CreateCommand();
                command.CommandText = Query;
                var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                await using (reader.ConfigureAwait(false))
                {
                    return await reader.ReadAsync(cancellationToken).ConfigureAwait(false)
                        ? new DatabaseGauges(
                            Healthy: true,
                            Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture),
                            Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture))
                        {
                            CacheHitRatio = Convert.ToDouble(reader.GetValue(2), CultureInfo.InvariantCulture),
                            SizeBytes = Convert.ToInt64(reader.GetValue(3), CultureInfo.InvariantCulture),
                            Deadlocks = Convert.ToInt64(reader.GetValue(4), CultureInfo.InvariantCulture),
                        }
                        : new DatabaseGauges(Healthy: true, Connections: null, MaxConnections: null);
                }
            }
        }
        catch (DbException)
        {
            return new DatabaseGauges(Healthy: false, Connections: null, MaxConnections: null);
        }
    }
}
