// <copyright file="SnapshotComparerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>Comparing a frozen result with today.</summary>
public sealed class SnapshotComparerTests
{
    private const string Columns = /*lang=json,strict*/ """[{"key":"name","label":"Name","kind":"dimension"},{"key":"amount","label":"Amount","kind":"measure"},{"key":"count","label":"Count","kind":"measure"}]""";

    /// <summary>Rows are matched by members; missing sides stay empty.</summary>
    [Fact]
    public void Compare_MatchesMembersAndKeepsTheForm()
    {
        var then = Result(/*lang=json,strict*/ """[{"name":"a","amount":"10.00","count":1},{"name":"gone","amount":"5.00","count":1}]""");
        var now = Result(/*lang=json,strict*/ """[{"name":"new","amount":"1.00","count":1},{"name":"a","amount":"12.50","count":3}]""");

        var comparison = SnapshotComparer.Compare(new DateOnly(2026, 1, 1), then, now);

        Assert.Equal(["name", "amount", "count"], comparison.Columns.Select(c => c.Key));
        Assert.Equal(["a", "gone", "new"], comparison.Rows.Select(r => (string?)r["name"]));
        var first = (SnapshotFigureDto)comparison.Rows[0]["amount"]!;
        Assert.Equal("2.50", first.Change);
        Assert.Equal(2m, ((SnapshotFigureDto)comparison.Rows[0]["count"]!).Change);
        var gone = (SnapshotFigureDto)comparison.Rows[1]["amount"]!;
        Assert.Null(gone.Current);
        Assert.Null(gone.Change);
    }

    /// <summary>Another grouping cannot be compared.</summary>
    [Fact]
    public void Compare_RefusesAnotherGrouping()
    {
        var then = Result("[]");
        var now = JsonSerializer.Deserialize<JsonElement>("""{"columns":[{"key":"city","label":"City","kind":"dimension"}],"rows":[]}""");

        var failure = Assert.Throws<FieldRuleViolationException>(() => SnapshotComparer.Compare(new DateOnly(2026, 1, 1), then, now));

        Assert.Equal("bi_snapshot_definition_changed", failure.Code);
    }

    private static JsonElement Result(string rows) => JsonSerializer.Deserialize<JsonElement>($$"""{"columns":{{Columns}},"rows":{{rows}}}""");
}
