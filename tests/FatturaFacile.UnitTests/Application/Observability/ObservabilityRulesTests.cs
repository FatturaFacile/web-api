// <copyright file="ObservabilityRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using FatturaFacile.Domain.Observability;

#pragma warning disable JSON002 // The plan is a JSON literal on purpose.
namespace FatturaFacile.UnitTests.Application.Observability;

/// <summary>The pure rules of the observability module.</summary>
public sealed class ObservabilityRulesTests
{
    [Fact]
    public void Sanitizer_RemovesLiteralsAndGroupsShapes()
    {
        var first = SqlSanitizer.Normalize("SELECT * FROM t WHERE a = 'x''y' AND b = 42 -- note\n AND c IN (@p0, @p1);");
        var second = SqlSanitizer.Normalize("select * from t where a = 'z' and b = 7 and c in (@p0)");

        Assert.DoesNotContain("42", first, StringComparison.Ordinal);
        Assert.DoesNotContain("x''y", first, StringComparison.Ordinal);
        Assert.Equal(SqlSanitizer.Fingerprint(first), SqlSanitizer.Fingerprint(second));
        Assert.True(SqlSanitizer.IsSelect(first));
        Assert.False(SqlSanitizer.IsSelect("UPDATE t SET a = 1"));
    }

    [Fact]
    public void Profile_CountsSlowAndRepeatedReadsAndIgnoresItsOwnTables()
    {
        var profile = new QueryProfile(100, 1);

        profile.Record("SELECT 1", 150, "Sqlite", () => []);
        profile.Record("SELECT 2", 200, "Sqlite", () => []);
        profile.Record("SELECT * FROM observability_settings", 500, "Sqlite", () => []);

        Assert.Equal(2, profile.QueryCount);
        _ = Assert.Single(profile.Slow);
        Assert.Equal(2, Assert.Single(profile.Repeated(2)).Count);
    }

    [Theory]
    [InlineData(false, false, false, "degraded")]
    [InlineData(false, false, true, "degraded")]
    [InlineData(true, false, false, "operational")]
    public void Evaluation_UsesTheLatestProbes(bool lastOk, bool olderOk, bool onlyOne, string expected)
    {
        List<ConnectorCheck> recent = onlyOne ? [new() { Ok = lastOk }] : [new() { Ok = lastOk }, new() { Ok = olderOk }];

        Assert.Equal(expected, ConnectorEvaluation.Evaluate(recent, 100, 1000, maintenance: false, new ObservabilityOptions()));
    }

    [Fact]
    public void Evaluation_DetectsOutageMaintenanceSlownessAndExpiry()
    {
        var options = new ObservabilityOptions();
        List<ConnectorCheck> failures = [new(), new(), new()];

        Assert.Equal(ConnectorStates.Outage, ConnectorEvaluation.Evaluate(failures, 0, 1000, maintenance: false, options));
        Assert.Equal(ConnectorStates.Maintenance, ConnectorEvaluation.Evaluate(failures, 0, 1000, maintenance: true, options));
        Assert.Equal(ConnectorStates.Degraded, ConnectorEvaluation.Evaluate([new() { Ok = true, LatencyMs = 2000 }], 100, 1000, maintenance: false, options));
        Assert.Equal(ConnectorStates.Degraded, ConnectorEvaluation.Evaluate([new() { Ok = true, TlsDaysRemaining = 1 }], 100, 1000, maintenance: false, options));
        Assert.Equal(ConnectorStates.Degraded, ConnectorStates.Worst([ConnectorStates.Maintenance, ConnectorStates.Degraded]));
    }

    [Fact]
    public void Advisor_SuggestsAnIndexForAnExpensiveFilteredScan()
    {
        const string plan = """{"Plan":{"Node Type":"Seq Scan","Relation Name":"invoices","Total Cost":5000,"Filter":"(customer_id = ?)"}}""";

        var suggestion = Assert.Single(IndexAdvisor.Advise(plan, 1000));

        Assert.Equal("customer_id", Assert.Single(suggestion.Columns));
        Assert.Empty(IndexAdvisor.Advise(plan, 10_000));
    }
}
