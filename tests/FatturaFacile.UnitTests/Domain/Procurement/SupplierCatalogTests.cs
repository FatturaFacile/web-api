// <copyright file="SupplierCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierCatalogTests
{
    [Fact]
    public void New_TrimsTheTextsAndAppliesTheDefaults()
    {
        var supplier = Guid.NewGuid();

        var catalog = new SupplierCatalog(supplier, "  PN-1 ", " Bolt ");

        Assert.Equal((supplier, "PN-1", "Bolt"), (catalog.SupplierId, catalog.SupplierPartNumber, catalog.Name));
        Assert.Equal(("PCE", 7, 1m, true), (catalog.Uom, catalog.LeadTimeDays, catalog.MinimumOrderQuantity, catalog.IsActive));
        Assert.Null(catalog.InternalSku);
        Assert.Null(catalog.Description);
        Assert.Null(catalog.ItemCategory);
    }

    [Fact]
    public void New_RejectsAnEmptySupplierAndEmptyOrLongTexts()
    {
        Assert.Throws<ArgumentException>(() => new SupplierCatalog(Guid.Empty, "PN", "Bolt"));
        Assert.Throws<ArgumentException>(() => new SupplierCatalog(Guid.NewGuid(), " ", "Bolt"));
        Assert.Throws<ArgumentException>(() => new SupplierCatalog(Guid.NewGuid(), "PN", string.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierCatalog(Guid.NewGuid(), new string('p', 101), "Bolt"));
    }

    [Fact]
    public void AssignTenantAndCompany_StampTheScope()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        catalog.AssignTenant(tenant);
        catalog.AssignCompany(company);

        Assert.Equal((tenant, company), (catalog.TenantId, catalog.CompanyId));
    }

    [Fact]
    public void Setters_ChangeTheFieldsAndTrim()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");

        catalog.SetPartNumber(" PN-2 ");
        catalog.SetName(" Nut ");
        catalog.SetInternalSku(" SKU-9 ");
        catalog.SetDescription(" Hex ");
        catalog.SetUom("BOX");
        catalog.SetActive(active: false);

        Assert.Equal(("PN-2", "Nut", "SKU-9", "Hex", "BOX", false), (catalog.SupplierPartNumber, catalog.Name, catalog.InternalSku, catalog.Description, catalog.Uom, catalog.IsActive));
    }

    [Fact]
    public void SetInternalSkuAndDescription_ClearOnBlank()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");
        catalog.SetInternalSku("SKU");
        catalog.SetDescription("Text");

        catalog.SetInternalSku("  ");
        catalog.SetDescription(null);

        Assert.Null(catalog.InternalSku);
        Assert.Null(catalog.Description);
    }

    [Fact]
    public void SetLeadTimeDays_AcceptsTheRangeAndRejectsTheRest()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");

        catalog.SetLeadTimeDays(0);
        var zero = catalog.LeadTimeDays;
        catalog.SetLeadTimeDays(SupplierCatalog.MaxLeadTimeDays);

        Assert.Equal((0, 3650), (zero, catalog.LeadTimeDays));
        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.SetLeadTimeDays(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.SetLeadTimeDays(3651));
    }

    [Fact]
    public void SetMinimumOrderQuantity_RoundsToFourDecimalsAndRejectsNonPositive()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");

        catalog.SetMinimumOrderQuantity(2.123456m);

        Assert.Equal(2.1235m, catalog.MinimumOrderQuantity);
        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.SetMinimumOrderQuantity(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.SetMinimumOrderQuantity(-1m));
    }
}
