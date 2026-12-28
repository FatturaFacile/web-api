// <copyright file="PostgresQueryPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FatturaFacile.Infrastructure.Observability;

/// <summary>
/// Requests "EXPLAIN (FORMAT JSON)" of a read inside a read-only transaction that is always rolled back. Plans exist only
/// on PostgreSQL; other databases answer "unsupported". The statement is planned, never executed.
/// </summary>
/// <param name="factory">The context factory.</param>
public sealed class PostgresQueryPlanner(IDbContextFactory<ApplicationDbContext> factory) : IQueryPlanner
{
    /// <inheritdoc/>
    public Task<QueryPlan> ExplainAsync(CapturedStatement statement, int timeoutMs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return ExplainCoreAsync(statement, timeoutMs, cancellationToken);
    }

    private static bool Explainable(CapturedStatement statement)
    {
        var sql = statement.RawSql.Trim().TrimEnd(';');
        return !sql.Contains(';', StringComparison.Ordinal) && SqlSanitizer.IsSelect(sql);
    }

    private static JsonNode? Redact(JsonNode? node) => node switch
    {
        JsonObject map => new JsonObject(map.Select(p => KeyValuePair.Create(p.Key, Redact(p.Value)))),
        JsonArray list => new JsonArray([.. list.Select(Redact)]),
        JsonValue value when value.TryGetValue<string>(out var text) => JsonValue.Create(TelemetryRedactor.Redact(SqlSanitizer.Normalize(text))),
        null => null,
        _ => node.DeepClone(),
    };

    private static void AddParameters(DbCommand command, IReadOnlyList<SqlParameterValue> parameters)
    {
        foreach (var parameter in parameters)
        {
            var added = command.CreateParameter();
            added.ParameterName = parameter.Name;
            added.Value = parameter.Value ?? DBNull.Value;
            _ = command.Parameters.Add(added);
        }
    }

    [SuppressMessage("Security", "S2077:Formatting SQL queries is security-sensitive", Justification = "The statement was produced by EF Core; its values stay parameters.")]
    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "The statement was produced by EF Core; its values stay parameters.")]
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A plan is optional diagnostics.")]
    private async Task<QueryPlan> ExplainCoreAsync(CapturedStatement statement, int timeoutMs, CancellationToken cancellationToken)
    {
        var context = await factory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            if (context.Database.ProviderName?.Contains("Npgsql", StringComparison.Ordinal) != true)
            {
                return new QueryPlan(PlanStatuses.Unsupported, Json: null);
            }

            if (!Explainable(statement))
            {
                return new QueryPlan(PlanStatuses.Skipped, Json: null);
            }

            try
            {
                var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken).ConfigureAwait(false);
                await using (transaction.ConfigureAwait(false))
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET TRANSACTION READ ONLY", cancellationToken).ConfigureAwait(false);
                    var timeout = Math.Max(100, timeoutMs).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    _ = await context.Database.ExecuteSqlAsync($"SELECT set_config('statement_timeout', {timeout}, true)", cancellationToken).ConfigureAwait(false);
                    await using var command = context.Database.GetDbConnection().CreateCommand();
                    command.Transaction = transaction.GetDbTransaction();
                    command.CommandText = "EXPLAIN (FORMAT JSON) " + statement.RawSql.Trim().TrimEnd(';');
                    AddParameters(command, statement.Parameters);
                    var raw = Convert.ToString(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false), System.Globalization.CultureInfo.InvariantCulture);
                    await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                    var plan = raw is null ? null : (JsonNode.Parse(raw) as JsonArray)?.FirstOrDefault();
                    return plan is null
                        ? new QueryPlan(PlanStatuses.Failed, Json: null)
                        : new QueryPlan(PlanStatuses.Available, Redact(plan)!.ToJsonString());
                }
            }
            catch (Exception exception) when (exception is DbException or JsonException or InvalidOperationException)
            {
                return new QueryPlan(PlanStatuses.Failed, Json: null);
            }
        }
    }
}
