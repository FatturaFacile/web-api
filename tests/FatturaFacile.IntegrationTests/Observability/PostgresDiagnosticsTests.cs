// <copyright file="PostgresDiagnosticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Infrastructure.Observability;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Observability;

/// <summary>The gauges, the statement statistics and the plans, against a scripted PostgreSQL server and against SQLite.</summary>
public sealed class PostgresDiagnosticsTests
{
    private const string Select = "SELECT name FROM contacts WHERE id = @__p_0 AND note = @__p_1;";

    [Fact]
    public async Task OtherDatabases_AreOnlyPinged()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        var gauges = await new DatabaseGaugeReader(factory).ReadAsync(default);
        var statements = await new PostgresStatementStatistics(factory).TopAsync(5, default);
        var plan = await new PostgresQueryPlanner(factory).ExplainAsync(Statement("SELECT 1"), 1000, default);

        Assert.Equal(new DatabaseGauges(Healthy: true, Connections: null, MaxConnections: null), gauges);
        Assert.Equal((false, "not_postgres"), (statements.Available, statements.Reason));
        Assert.Equal(new QueryPlan(PlanStatuses.Unsupported, Json: null), plan);
    }

    [Fact]
    public async Task Gauges_ReadTheServerFigures()
    {
        await using var server = new FakePostgresServer(_ => PgReply.Table(
            [PgReply.BigIntOid, PgReply.TextOid, PgReply.DoubleOid, PgReply.BigIntOid, PgReply.BigIntOid],
            [12L, "100", 0.75d, 5_000_000_000L, 2L]));
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var gauges = await new DatabaseGaugeReader(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).ReadAsync(default);

        var expected = new DatabaseGauges(Healthy: true, 12, 100) { CacheHitRatio = 0.75, SizeBytes = 5_000_000_000, Deadlocks = 2 };
        Assert.Equal(expected, gauges);
        Assert.Contains("pg_stat_database", Assert.Single(server.Statements), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gauges_WithoutARowOnlyTellThatTheServerAnswers()
    {
        await using var server = new FakePostgresServer(_ => PgReply.Table([PgReply.BigIntOid]));
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var gauges = await new DatabaseGaugeReader(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).ReadAsync(default);

        Assert.Equal(new DatabaseGauges(Healthy: true, Connections: null, MaxConnections: null), gauges);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("28000")]
    public async Task Gauges_AFailingServerIsUnhealthy(string? refusal)
    {
        await using var server = new FakePostgresServer(_ => PgReply.Error("42501"), refusal);
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var gauges = await new DatabaseGaugeReader(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).ReadAsync(default);

        Assert.Equal(new DatabaseGauges(Healthy: false, Connections: null, MaxConnections: null), gauges);
    }

    [Fact]
    public async Task Statements_AreListedRedactedAndCut()
    {
        var longQuery = "SELECT " + new string('a', 3000);
        await using var server = new FakePostgresServer(_ => PgReply.Table(
            [PgReply.TextOid, PgReply.BigIntOid, PgReply.DoubleOid, PgReply.DoubleOid, PgReply.BigIntOid],
            ["SELECT * FROM users WHERE name = 'Ada'", 5L, 1.23456d, 10.5d, 7L],
            [longQuery, 1L, 2d, 2d, 0L]));
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var report = await new PostgresStatementStatistics(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).TopAsync(2, default);

        Assert.True(report.Available);
        Assert.Null(report.Reason);
        Assert.Equal(new StatementDto("SELECT * FROM users WHERE name = ?", 5, 1.235, 10.5, 7), report.Statements[0]);
        Assert.Equal(2000, report.Statements[1].Query.Length);
        Assert.Contains("pg_stat_statements", Assert.Single(server.Statements), StringComparison.Ordinal);
        Assert.Single(server.Parameters);
    }

    [Theory]
    [InlineData("42501", null, "permission_denied")]
    [InlineData("42P01", null, "extension_missing")]
    [InlineData("42P01", "28000", "extension_missing")]
    public async Task Statements_SayWhyTheyCannotBeRead(string error, string? refusal, string reason)
    {
        await using var server = new FakePostgresServer(_ => PgReply.Error(error), refusal);
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var report = await new PostgresStatementStatistics(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).TopAsync(5, default);

        Assert.Equal((false, reason), (report.Available, report.Reason));
        Assert.Empty(report.Statements);
    }

    [Theory]
    [InlineData("UPDATE contacts SET name = 'x'")]
    [InlineData("SELECT 1; DELETE FROM contacts")]
    public async Task Planner_SkipsWhatIsNotOneRead(string sql)
    {
        await using var server = new FakePostgresServer(_ => null);
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();

        var plan = await new PostgresQueryPlanner(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider)).ExplainAsync(Statement(sql), 1000, default);

        Assert.Equal(new QueryPlan(PlanStatuses.Skipped, Json: null), plan);
        Assert.Empty(server.Statements);
    }

    [Fact]
    public async Task Planner_ExplainsInAReadOnlyTransactionAndRedactsThePlan()
    {
        const string Plan = /*lang=json,strict*/ """[{"Plan":{"Node Type":"Seq Scan","Total Cost":12.5,"Parallel Aware":false,"Alias":null,"Output":["(name = 'Ada')",5]}}]""";
        await using var server = new FakePostgresServer(sql => Explains(sql, Plan));
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var planner = new PostgresQueryPlanner(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider));

        var result = await planner.ExplainAsync(Statement(Select, new SqlParameterValue("@__p_0", 7), new SqlParameterValue("@__p_1", null)), 1, default);

        Assert.Equal(PlanStatuses.Available, result.Status);
        using var json = JsonDocument.Parse(result.Json!);
        var node = json.RootElement.GetProperty("Plan");
        Assert.Equal("Seq Scan", node.GetProperty("Node Type").GetString());
        Assert.Equal(12.5m, node.GetProperty("Total Cost").GetDecimal());
        Assert.False(node.GetProperty("Parallel Aware").GetBoolean());
        Assert.Equal(JsonValueKind.Null, node.GetProperty("Alias").ValueKind);
        Assert.Equal("(name = ?)", node.GetProperty("Output")[0].GetString());
        Assert.Equal(5, node.GetProperty("Output")[1].GetInt32());
        Assert.Contains("SET TRANSACTION READ ONLY", server.Statements);
        Assert.Contains(server.Statements, s => s.StartsWith("EXPLAIN (FORMAT JSON) SELECT name", StringComparison.Ordinal) && s[^1] != ';');
        Assert.Equal("ROLLBACK", server.Statements[^1]);
        Assert.Contains("100", server.Parameters);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("[]")]
    [InlineData("not json")]
    [InlineData(null)]
    public async Task Planner_AnUnreadablePlanFails(string? plan)
    {
        await using var server = new FakePostgresServer(sql => Explains(sql, plan));
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var planner = new PostgresQueryPlanner(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider));

        var result = await planner.ExplainAsync(Statement("SELECT 1"), 1000, default);

        Assert.Equal(new QueryPlan(PlanStatuses.Failed, Json: null), result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("28000")]
    public async Task Planner_ADatabaseErrorFails(string? refusal)
    {
        await using var server = new FakePostgresServer(
            sql => sql.StartsWith("EXPLAIN", StringComparison.Ordinal) ? PgReply.Error("42P01") : null,
            refusal);
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var planner = new PostgresQueryPlanner(new PostgresContextFactory(server.ConnectionString, scope.ServiceProvider));

        var result = await planner.ExplainAsync(Statement("SELECT 1"), 1000, default);

        Assert.Equal(new QueryPlan(PlanStatuses.Failed, Json: null), result);
    }

    private static CapturedStatement Statement(string sql, params SqlParameterValue[] parameters) =>
        new("fingerprint", sql, sql, parameters, 500, "Npgsql.EntityFrameworkCore.PostgreSQL");

    private static PgReply? Explains(string sql, string? plan) => sql switch
    {
        _ when sql.Contains("set_config", StringComparison.Ordinal) => PgReply.Table([PgReply.TextOid], ["100ms"]),
        _ when !sql.StartsWith("EXPLAIN", StringComparison.Ordinal) => null,
        _ when plan is null => PgReply.Table([PgReply.TextOid]),
        _ => PgReply.Table([PgReply.TextOid], [plan]),
    };
}
