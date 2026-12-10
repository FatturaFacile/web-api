// <copyright file="TenantRowOrderingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Infrastructure.TenantBackups;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The insertion order of the rows of a table that points to itself.
/// </summary>
public sealed class TenantRowOrderingTests
{
    private static readonly TenantSelfReference Reference = new("parent_id", "id");

    [Fact]
    public void Parents_ComeBeforeTheirChildren()
    {
        using var document = JsonDocument.Parse("""[["c","b"],["b","a"],["a",null],["d","missing"]]""");
        var table = new TenantArchiveTable(["id", "parent_id"], [.. document.RootElement.EnumerateArray()]);

        var ordered = TenantRowOrdering.OrderBySelfReference(table, Reference);

        Assert.Equal(["a", "d", "b", "c"], [.. ordered.Select(r => r[0].GetString() ?? string.Empty)]);
    }

    [Fact]
    public void ACycle_KeepsItsOrder()
    {
        using var document = JsonDocument.Parse("""[["a","b"],["b","a"]]""");
        var table = new TenantArchiveTable(["id", "parent_id"], [.. document.RootElement.EnumerateArray()]);

        var ordered = TenantRowOrdering.OrderBySelfReference(table, Reference);

        Assert.Equal(["a", "b"], [.. ordered.Select(r => r[0].GetString() ?? string.Empty)]);
    }

    [Fact]
    public void ATableWithoutTheColumns_KeepsItsOrder()
    {
        using var document = JsonDocument.Parse("""[["b"],["a"]]""");
        var table = new TenantArchiveTable(["id"], [.. document.RootElement.EnumerateArray()]);

        var ordered = TenantRowOrdering.OrderBySelfReference(table, Reference);

        Assert.Equal(["b", "a"], [.. ordered.Select(r => r[0].GetString() ?? string.Empty)]);
    }

    [Fact]
    public void TheArguments_AreChecked()
    {
        _ = Assert.Throws<ArgumentNullException>(() => TenantRowOrdering.OrderBySelfReference(null!, Reference));
        _ = Assert.Throws<ArgumentNullException>(() => TenantRowOrdering.OrderBySelfReference(new TenantArchiveTable([], []), null!));
    }
}
