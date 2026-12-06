// <copyright file="SupplierCatalogItemResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class SupplierCatalogItemResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Resolve_ACatalogueEntryGivesItsSupplierDescriptionUnitAndCheapestValidPrice()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-9", "Bolt", c =>
        {
            c.SetDescription("Steel bolt M8");
            c.SetUom("BOX");
        });
        _ = _harness.AddPrice(catalog.Id, 9m, minQuantity: 10m);
        _ = _harness.AddPrice(catalog.Id, 12m, minQuantity: 1m);
        _ = _harness.AddPrice(catalog.Id, 1m, validFrom: "2027-01-01");
        _ = _harness.AddPrice(catalog.Id, 2m, validFrom: "2025-01-01", validTo: "2025-12-31");

        var resolved = await Resolver().ResolveAsync(catalog.Id, CancellationToken.None);

        Assert.NotNull(resolved);
        Assert.Equal((catalog.Id, supplier.Id, "Steel bolt M8", "BOX", 12m), (resolved.SupplierCatalogId, resolved.SuggestedSupplierId, resolved.Description, resolved.UnitOfMeasure, resolved.EstimatedUnitPrice));
    }

    [Fact]
    public async Task Resolve_ACatalogueEntryWithoutDescriptionOrPriceFallsBackToItsNameAndZero()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-9", "Bolt");

        var resolved = await Resolver().ResolveAsync(catalog.Id, CancellationToken.None);

        Assert.Equal(("Bolt", 0m), (resolved!.Description, resolved.EstimatedUnitPrice));
    }

    [Fact]
    public async Task Resolve_AnUnknownCatalogueEntryFallsBackToTheProduct()
    {
        var product = Guid.NewGuid();

        var resolved = await Resolver().ResolveAsync(product, CancellationToken.None);

        Assert.NotNull(resolved);
        Assert.Equal((null, null, "PCS", 0m), (resolved.SupplierCatalogId, resolved.SuggestedSupplierId, resolved.UnitOfMeasure, resolved.EstimatedUnitPrice));
    }

    [Fact]
    public async Task Resolve_AnUnknownProductResolvesToNothing()
    {
        _harness.Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var resolved = await Resolver().ResolveAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(resolved);
    }

    private ICatalogItemResolver Resolver() => _harness.Service<ICatalogItemResolver>();
}
