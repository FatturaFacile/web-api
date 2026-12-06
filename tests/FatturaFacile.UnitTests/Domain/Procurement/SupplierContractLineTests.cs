// <copyright file="SupplierContractLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierContractLineTests
{
    [Fact]
    public void New_TrimsTheDescriptionAndAppliesTheDefaults()
    {
        var contract = Guid.NewGuid();

        var line = new SupplierContractLine(contract, " Bolts ", 1.23456m, TestDays.Of("2026-01-01"));

        Assert.Equal((contract, "Bolts", 1.2346m, "PCE", 22m, 0m), (line.SupplierContractId, line.Description, line.UnitPrice, line.Uom, line.TaxRate, line.ReleasedQuantity));
        Assert.Null(line.CommittedQuantity);
        Assert.Null(line.RemainingQuantity);
        Assert.Null(line.PriceValidTo);
        Assert.Null(line.SupplierCatalogId);
    }

    [Fact]
    public void New_RejectsInvalidArguments()
    {
        var from = TestDays.Of("2026-01-01");

        Assert.Throws<ArgumentException>(() => new SupplierContractLine(Guid.Empty, "Bolts", 1m, from));
        Assert.Throws<ArgumentException>(() => new SupplierContractLine(Guid.NewGuid(), " ", 1m, from));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierContractLine(Guid.NewGuid(), "Bolts", -1m, from));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var line = New();
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }

    [Fact]
    public void Setters_ChangeTheOptionalFields()
    {
        var line = New();
        var catalog = Guid.NewGuid();

        line.SetCatalog(catalog);
        line.SetUom(" BOX ");
        line.SetTaxRate(7.777m);

        Assert.Equal((catalog, "BOX", 7.78m), (line.SupplierCatalogId, line.Uom, line.TaxRate));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetTaxRate(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetTaxRate(100.01m));
        Assert.Throws<ArgumentException>(() => line.SetUom(" "));
    }

    [Fact]
    public void CommittedQuantity_DrivesTheRemainingQuantity()
    {
        var line = New();

        line.SetCommittedQuantity(100m);
        line.Release(30.5m);

        Assert.Equal((100m, 30.5m, 69.5m), (line.CommittedQuantity, line.ReleasedQuantity, line.RemainingQuantity));
        line.SetCommittedQuantity(null);
        Assert.Null(line.CommittedQuantity);
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetCommittedQuantity(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.Release(0m));
    }

    [Fact]
    public void SetPriceValidTo_RejectsADayBeforeTheStart()
    {
        var line = New();

        line.SetPriceValidTo(TestDays.Of("2026-06-30"));
        var stored = line.PriceValidTo;
        line.SetPriceValidTo(null);

        Assert.Equal(TestDays.Of("2026-06-30"), stored);
        Assert.Null(line.PriceValidTo);
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetPriceValidTo(TestDays.Of("2025-12-31")));
    }

    [Theory]
    [InlineData("2025-12-31", false)]
    [InlineData("2026-01-01", true)]
    [InlineData("2026-06-30", true)]
    [InlineData("2026-07-01", false)]
    public void IsPriceValidOn_ChecksTheValidityInclusively(string day, bool expected)
    {
        var line = New();
        line.SetPriceValidTo(TestDays.Of("2026-06-30"));

        Assert.Equal(expected, line.IsPriceValidOn(TestDays.Of(day)));
    }

    [Fact]
    public void IsPriceValidOn_AnOpenEndedPriceNeverExpires() =>
        Assert.True(New().IsPriceValidOn(TestDays.Of("2099-01-01")));

    private static SupplierContractLine New() =>
        new(Guid.NewGuid(), " Bolts ", 1.23456m, TestDays.Of("2026-01-01"));
}
