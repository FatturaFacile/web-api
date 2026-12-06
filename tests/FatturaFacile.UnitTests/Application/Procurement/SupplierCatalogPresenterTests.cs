// <copyright file="SupplierCatalogPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierCatalogPresenterTests
{
    [Fact]
    public void Map_WritesTheQuantityWithFourDecimalsAndIncludesThePrices()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN-1", "Bolt");
        catalog.SetInternalSku("SKU");
        catalog.SetMinimumOrderQuantity(2.5m);
        var price = new SupplierPriceList(catalog.Id, "chf", 10m, 1.5m, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));

        var dto = SupplierCatalogPresenter.Map(catalog, [price]);

        Assert.Equal((catalog.Id, catalog.SupplierId, "PN-1", "SKU", "Bolt", "PCE", 7, "2.5000", true), (dto.Id, dto.SupplierId, dto.SupplierPartNumber, dto.InternalSku, dto.Name, dto.Uom, dto.LeadTimeDays, dto.MinimumOrderQuantity, dto.IsActive));
        var mapped = Assert.Single(dto.Prices);
        Assert.Equal(("CHF", "10.0000", "1.5000", TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31")), (mapped.Currency, mapped.MinQuantity, mapped.UnitPrice, mapped.ValidFrom, mapped.ValidTo));
    }

    [Fact]
    public void MapPrice_KeepsAnOpenEndedValidityNull()
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 2m, TestDays.Of("2026-01-01"), null);

        var dto = SupplierCatalogPresenter.MapPrice(price);

        Assert.Equal((price.Id, "1.0000", "2.0000"), (dto.Id, dto.MinQuantity, dto.UnitPrice));
        Assert.Null(dto.ValidTo);
    }

    [Fact]
    public void Map_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SupplierCatalogPresenter.Map(null!, []));
        Assert.Throws<ArgumentNullException>(() => SupplierCatalogPresenter.Map(new SupplierCatalog(Guid.NewGuid(), "P", "N"), null!));
        Assert.Throws<ArgumentNullException>(() => SupplierCatalogPresenter.MapPrice(null!));
    }
}
