// <copyright file="TenantProfilePersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Infrastructure.Persistence.Conventions;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class TenantProfilePersistenceTests
{
    [Fact]
    public void JsonMapConverter_RoundTripsTheSettings()
    {
        var map = Map(/*lang=json,strict*/ """{ "a": 1, "nested": { "b": [true, null] } }""");

        var json = (string)JsonColumnConversions.JsonMapConverter.ConvertToProvider(map)!;
        var back = (IReadOnlyDictionary<string, JsonElement>)JsonColumnConversions.JsonMapConverter.ConvertFromProvider(json)!;
        var blank = (IReadOnlyDictionary<string, JsonElement>)JsonColumnConversions.JsonMapConverter.ConvertFromProvider("  ")!;
        var literalNull = (IReadOnlyDictionary<string, JsonElement>)JsonColumnConversions.JsonMapConverter.ConvertFromProvider("null")!;

        Assert.Equal(["a", "nested"], back.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(1, back["a"].GetInt32());
        Assert.True(back["nested"].GetProperty("b")[0].GetBoolean());
        Assert.Empty(blank);
        Assert.Empty(literalNull);
    }

    [Fact]
    public void JsonMapComparer_ComparesByContentAndSnapshotsDeeply()
    {
        var comparer = JsonColumnConversions.JsonMapComparer;
        var left = Map(/*lang=json,strict*/ """{ "a": 1 }""");

        var snapshot = comparer.Snapshot(left)!;

        Assert.True(comparer.Equals(left, Map(/*lang=json,strict*/ """{ "a": 1 }""")));
        Assert.False(comparer.Equals(left, Map(/*lang=json,strict*/ """{ "a": 2 }""")));
        Assert.Equal(comparer.GetHashCode(left), comparer.GetHashCode(Map(/*lang=json,strict*/ """{ "a": 1 }""")));
        Assert.NotSame(left, snapshot);
        Assert.Equal(1, snapshot["a"].GetInt32());
    }

    private static Dictionary<string, JsonElement> Map(string json) =>
        JsonElement.Parse(json).Deserialize<Dictionary<string, JsonElement>>() ?? [];
}
