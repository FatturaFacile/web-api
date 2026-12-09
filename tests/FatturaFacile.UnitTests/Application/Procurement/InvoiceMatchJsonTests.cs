// <copyright file="InvoiceMatchJsonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchJsonTests
{
    [Fact]
    public void Array_SerializesTheValues() => Assert.Equal("[\"a\",\"b\"]", InvoiceMatchJson.Array(["a", "b"]));

    [Fact]
    public void Snapshot_SerializesTheTolerances()
    {
        var json = InvoiceMatchJson.Snapshot([new MatchTolerance(1m, 2m, 3m, 4m)]);

        Assert.StartsWith("[{", json, StringComparison.Ordinal);
        Assert.Contains("\"price_tolerance_percent\":\"1.00\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Details_ReturnsAnEmptyArrayWithoutValues()
    {
        Assert.Equal("[]", InvoiceMatchJson.Details(new Dictionary<string, object?>()));
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", InvoiceMatchJson.Details(new Dictionary<string, object?> { ["a"] = 1 }));
    }

    [Fact]
    public void Guards_RejectNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchJson.Array(null!));
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchJson.Snapshot(null!));
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchJson.Details(null!));
    }
}
