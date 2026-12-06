// <copyright file="SupplierCatalogApplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierCatalogApplierTests
{
    [Fact]
    public void Apply_CopiesEveryFieldThatWasSent()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");
        var input = new SupplierCatalogInput
        {
            SupplierPartNumber = Opt.S(" PN-2 "),
            Name = Opt.S(" Nut "),
            InternalSku = Opt.S("SKU"),
            Description = Opt.S("Hex"),
            Uom = Opt.S("BOX"),
            LeadTimeDays = Opt.I(30),
            MinimumOrderQuantity = ProcurementOpt.M(2.5m),
            IsActive = Opt.B(false),
        };

        SupplierCatalogApplier.Apply(catalog, input);

        Assert.Equal(("PN-2", "Nut", "SKU", "Hex", "BOX", 30, 2.5m, false), (catalog.SupplierPartNumber, catalog.Name, catalog.InternalSku, catalog.Description, catalog.Uom, catalog.LeadTimeDays, catalog.MinimumOrderQuantity, catalog.IsActive));
    }

    [Fact]
    public void Apply_LeavesAbsentFieldsAlone()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");
        catalog.SetInternalSku("SKU");

        SupplierCatalogApplier.Apply(catalog, new SupplierCatalogInput());

        Assert.Equal(("PN", "Bolt", "SKU", "PCE", 7, 1m, true), (catalog.SupplierPartNumber, catalog.Name, catalog.InternalSku, catalog.Uom, catalog.LeadTimeDays, catalog.MinimumOrderQuantity, catalog.IsActive));
    }

    [Fact]
    public void Apply_AnExplicitNullClearsTheNullableFields()
    {
        var catalog = new SupplierCatalog(Guid.NewGuid(), "PN", "Bolt");
        catalog.SetInternalSku("SKU");
        catalog.SetDescription("Text");

        SupplierCatalogApplier.Apply(catalog, new SupplierCatalogInput { InternalSku = Opt.S(null), Description = Opt.S(null) });

        Assert.Null(catalog.InternalSku);
        Assert.Null(catalog.Description);
    }

    [Fact]
    public void Apply_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SupplierCatalogApplier.Apply(null!, new SupplierCatalogInput()));
        Assert.Throws<ArgumentNullException>(() => SupplierCatalogApplier.Apply(new SupplierCatalog(Guid.NewGuid(), "P", "N"), null!));
    }
}
