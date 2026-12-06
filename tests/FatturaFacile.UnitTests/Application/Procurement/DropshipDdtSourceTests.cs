// <copyright file="DropshipDdtSourceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipDdtSourceTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Source_CarriesTheDocumentFactsTheBuilderPrints()
    {
        var (dropship, order, line) = _harness.AddDropshipment();
        var day = new DateOnly(2026, 12, 1);

        var source = new DropshipDdtSource("DDT-1", day, null, order, null, dropship, [line]);

        Assert.Equal(("DDT-1", day), (source.Number, source.IssuedOn));
        Assert.Same(order, source.Order);
        Assert.Same(dropship, source.Dropship);
        Assert.Null(source.Tenant);
        Assert.Null(source.Supplier);
        Assert.Same(line, Assert.Single(source.Lines));
    }

    [Fact]
    public void Source_IsAValueRecord()
    {
        var (dropship, order, line) = _harness.AddDropshipment();
        var day = new DateOnly(2026, 12, 1);
        var first = new DropshipDdtSource("DDT-1", day, null, order, null, dropship, [line]);

        var changed = first with { Number = "DDT-2" };

        Assert.Equal("DDT-2", changed.Number);
        Assert.NotEqual(first, changed);
        Assert.Equal(first, first with { });
    }
}
