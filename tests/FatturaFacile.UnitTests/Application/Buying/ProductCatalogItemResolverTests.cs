// <copyright file="ProductCatalogItemResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Catalog.PriceLists;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class ProductCatalogItemResolverTests
{
    [Fact]
    public async Task Resolve_AKnownProductGivesTheDefaults()
    {
        var product = Guid.NewGuid();
        var lookup = new Mock<IProductLookup>();
        lookup.Setup(l => l.ExistsAsync(product, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var resolved = await new ProductCatalogItemResolver(lookup.Object).ResolveAsync(product, CancellationToken.None);

        Assert.Equal(new ResolvedCatalogItem(null, null, null, "PCS", 0m), resolved);
    }

    [Fact]
    public async Task Resolve_AnUnknownProductGivesNothing()
    {
        var lookup = new Mock<IProductLookup>();
        lookup.Setup(l => l.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var resolved = await new ProductCatalogItemResolver(lookup.Object).ResolveAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(resolved);
    }
}
