// <copyright file="PostgresStatementStatistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using System.Globalization;
using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Observability;

/// <summary>Reads "pg_stat_statements", and says why it cannot.</summary>
/// <param name="factory">The context factory.</param>
public sealed class PostgresStatementStatistics(IDbContextFactory<ApplicationDbContext> factory) : IStatementStatistics
{
    private const string Query =
        "SELECT query, calls, mean_exec_time, total_exec_time, rows FROM pg_stat_statements "
        + "WHERE dbid = (SELECT oid FROM pg_database WHERE datname = current_database()) ORDER BY mean_exec_time DESC LIMIT @limit";

    /// <inheritdoc/>
    public async Task<StatementReportDto> TopAsync(int limit, CancellationToken cancellationToken)
    {
        var context = await factory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            if (context.Database.ProviderName?.Contains("Npgsql", StringComparison.Ordinal) != true)
            {
                return Unavailable("not_postgres");
            }

            try
            {
                await context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
                await using var command = context.Database.GetDbConnection().CreateCommand();
                command.CommandText = Query;
                var parameter = command.CreateParameter();
                parameter.ParameterName = "limit";
                parameter.Value = limit;
                _ = command.Parameters.Add(parameter);
                var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                await using (reader.ConfigureAwait(false))
                {
                    var statements = new List<StatementDto>();
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        var sql = TelemetryRedactor.Redact(SqlSanitizer.Normalize(reader.GetString(0)));
                        statements.Add(new StatementDto(
                            sql[..Math.Min(sql.Length, 2000)],
                            Convert.ToInt64(reader.GetValue(1), CultureInfo.InvariantCulture),
                            Math.Round(Convert.ToDouble(reader.GetValue(2), CultureInfo.InvariantCulture), 3, MidpointRounding.ToEven),
                            Math.Round(Convert.ToDouble(reader.GetValue(3), CultureInfo.InvariantCulture), 3, MidpointRounding.ToEven),
                            Convert.ToInt64(reader.GetValue(4), CultureInfo.InvariantCulture)));
                    }

                    return new StatementReportDto(Available: true, Reason: null, Hint: null, statements);
                }
            }
            catch (DbException exception)
            {
                return Unavailable(string.Equals(exception.SqlState, "42501", StringComparison.Ordinal) ? "permission_denied" : "extension_missing");
            }
        }
    }

    private static StatementReportDto Unavailable(string reason) => new(Available: false, reason, Hint: null, []);
}
