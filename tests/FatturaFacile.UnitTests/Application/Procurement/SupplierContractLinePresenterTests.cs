// <copyright file="SupplierContractLinePresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierContractLinePresenterTests
{
    [Fact]
    public void Map_WritesThePriceQuantitiesAndRateAsFixedDecimalTexts()
    {
        var contract = Guid.NewGuid();
        var catalog = Guid.NewGuid();
        var line = new SupplierContractLine(contract, "Bolts", 1.5m, TestDays.Of("2026-01-01"));
        line.SetCatalog(catalog);
        line.SetCommittedQuantity(100m);
        line.Release(30m);
        line.SetPriceValidTo(TestDays.Of("2026-06-30"));

        var dto = SupplierContractLinePresenter.Map(line);

        Assert.Equal((line.Id, contract, catalog, "Bolts", "PCE", "1.5000", "22.00"), (dto.Id, dto.SupplierContractId, dto.SupplierCatalogId, dto.Description, dto.Uom, dto.UnitPrice, dto.TaxRate));
        Assert.Equal(("100.0000", "30.0000", "70.0000", TestDays.Of("2026-01-01"), TestDays.Of("2026-06-30")), (dto.CommittedQuantity, dto.ReleasedQuantity, dto.RemainingQuantity, dto.PriceValidFrom, dto.PriceValidTo));
    }

    [Fact]
    public void Map_AnUnlimitedLineHasNoCommittedOrRemainingQuantity()
    {
        var line = new SupplierContractLine(Guid.NewGuid(), "Bolts", 1m, TestDays.Of("2026-01-01"));

        var dto = SupplierContractLinePresenter.Map(line);

        Assert.Null(dto.CommittedQuantity);
        Assert.Null(dto.RemainingQuantity);
        Assert.Null(dto.PriceValidTo);
        Assert.Equal("0.0000", dto.ReleasedQuantity);
    }

    [Fact]
    public void Map_RejectsAMissingLine() =>
        Assert.Throws<ArgumentNullException>(() => SupplierContractLinePresenter.Map(null!));
}
