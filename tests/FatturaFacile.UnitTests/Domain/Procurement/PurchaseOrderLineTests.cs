// <copyright file="PurchaseOrderLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderLineTests
{
    private const string Name = "Bolts";

    [Fact]
    public void New_StoresTheArgumentsAndAppliesTheDefaults()
    {
        var order = Guid.NewGuid();

        var line = new PurchaseOrderLine(order, 2, " Bolts M8 ", 12.5m);

        Assert.Equal((order, 2, "Bolts M8", 12.5m), (line.PurchaseOrderId, line.LineNumber, line.Description, line.QuantityOrdered));
        Assert.Equal((PurchaseOrderLine.DefaultUom, 1m, PurchaseOrderLine.DefaultTaxRate, true), (line.Uom, line.UomConversionFactor, line.TaxRate, line.ReceiptRequired));
        Assert.Equal((0m, 0m, 0m, 0m, 0m), (line.QuantityReceived, line.QuantityInvoiced, line.QuantityCancelled, line.QuantityReturned, line.QuantityBaseReceived));
        Assert.Equal((0m, 0m, 0m, 0m), (line.UnitPrice, line.LineNetAmount, line.LineTaxAmount, line.LineTotalAmount));
        Assert.False(line.IsClosed);
        Assert.Null(line.TenantId);
        Assert.Null(line.BaseUom);
        Assert.Null(line.DiscountCascade);
        Assert.Null(line.ListUnitPrice);
        Assert.Null(line.UnitWeight);
        Assert.Null(line.QuantityConfirmed);
        Assert.Null(line.ExpectedDeliveryDate);
        Assert.Null(line.ConfirmedDeliveryDate);
        Assert.Null(line.PromisedDeliveryDate);
        Assert.Null(line.SupplierCatalogId);
        Assert.Null(line.SupplierContractLineId);
        Assert.Null(line.SalesOrderLineId);
        Assert.Null(line.SourceLineId);
        Assert.Null(line.CostCenterId);
        Assert.Null(line.ProjectId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void New_RejectsALineNumberThatIsNotPositive(int number) => _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderLine(Guid.NewGuid(), number, Name, 1m));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RejectsAQuantityThatIsNotPositive(int quantity) => _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderLine(Guid.NewGuid(), 1, Name, quantity));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void New_RejectsABlankDescription(string description) => _ = Assert.Throws<ArgumentException>(() => new PurchaseOrderLine(Guid.NewGuid(), 1, description, 1m));

    [Fact]
    public void New_RejectsADescriptionThatIsTooLong() => _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderLine(Guid.NewGuid(), 1, new string('d', PurchaseOrderLine.DescriptionMaxLength + 1), 1m));

    [Fact]
    public void New_AcceptsADescriptionOfTheMaximumLength()
    {
        var line = new PurchaseOrderLine(Guid.NewGuid(), 1, new string('d', PurchaseOrderLine.DescriptionMaxLength), 1m);

        Assert.Equal(PurchaseOrderLine.DescriptionMaxLength, line.Description.Length);
    }

    [Fact]
    public void AssignTenant_StoresAndClearsTheTenant()
    {
        var line = NewLine();
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);
        var assigned = line.TenantId;
        line.AssignTenant(null);

        Assert.Equal((Guid?)tenant, assigned);
        Assert.Null(line.TenantId);
    }

    [Fact]
    public void LinkSources_StoresTheCatalogAndTheContractLine()
    {
        var line = NewLine();
        var (catalog, contractLine) = (Guid.NewGuid(), Guid.NewGuid());

        line.LinkSources(catalog, contractLine);

        Assert.Equal((catalog, contractLine), (line.SupplierCatalogId, line.SupplierContractLineId));
    }

    [Fact]
    public void LinkSources_ClearsTheLinksWithNull()
    {
        var line = NewLine();
        line.LinkSources(Guid.NewGuid(), Guid.NewGuid());

        line.LinkSources(supplierCatalogId: null, supplierContractLineId: null);

        Assert.Null(line.SupplierCatalogId);
        Assert.Null(line.SupplierContractLineId);
    }

    [Fact]
    public void SetOrigin_StoresTheFourIdentifiers()
    {
        var line = NewLine();
        var (costCenter, project, salesLine, sourceLine) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        line.SetOrigin(costCenter, project, salesLine, sourceLine);

        Assert.Equal((costCenter, project, salesLine, sourceLine), (line.CostCenterId, line.ProjectId, line.SalesOrderLineId, line.SourceLineId));
    }

    [Fact]
    public void SetOrigin_ClearsTheIdentifiersWithNull()
    {
        var line = NewLine();
        line.SetOrigin(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        line.SetOrigin(costCenterId: null, projectId: null, salesOrderLineId: null, sourceLineId: null);

        Assert.Null(line.CostCenterId);
        Assert.Null(line.ProjectId);
        Assert.Null(line.SalesOrderLineId);
        Assert.Null(line.SourceLineId);
    }

    [Fact]
    public void SetExpectedDelivery_StoresAndClearsTheDay()
    {
        var line = NewLine();
        var day = TestDays.Of("2026-12-24");

        line.SetExpectedDelivery(day);
        var stored = line.ExpectedDeliveryDate;
        line.SetExpectedDelivery(null);

        Assert.Equal((DateOnly?)day, stored);
        Assert.Null(line.ExpectedDeliveryDate);
    }

    [Fact]
    public void ApplyTerms_StoresEveryFigure()
    {
        var line = NewLine();

        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = " CTN ",
            BaseUom = " KG ",
            UomConversionFactor = 12.5m,
            QuantityBaseOrdered = 125m,
            DiscountCascade = "[\"20.0000\"]",
            DiscountPercentEffective = 20m,
            UnitPrice = 8m,
            ListUnitPrice = 10m,
            UnitWeight = 1.5m,
            TaxRate = 8.1m,
            LineNetAmount = 80m,
            LineTaxAmount = 6.48m,
            LineTotalAmount = 86.48m,
        });

        Assert.Equal(("CTN", "KG", 12.5m, 125m), (line.Uom, line.BaseUom, line.UomConversionFactor, line.QuantityBaseOrdered));
        Assert.Equal(("[\"20.0000\"]", 20m, 8m, 10m, 1.5m), (line.DiscountCascade, line.DiscountPercentEffective, line.UnitPrice, line.ListUnitPrice, line.UnitWeight));
        Assert.Equal((8.1m, 80m, 6.48m, 86.48m), (line.TaxRate, line.LineNetAmount, line.LineTaxAmount, line.LineTotalAmount));
    }

    [Fact]
    public void ApplyTerms_KeepsTheOptionalFiguresEmpty()
    {
        var line = NewLine();

        line.ApplyTerms(Terms());

        Assert.Null(line.DiscountCascade);
        Assert.Null(line.ListUnitPrice);
        Assert.Null(line.UnitWeight);
        Assert.Equal(0m, line.DiscountPercentEffective);
    }

    [Fact]
    public void ApplyTerms_RejectsNullTerms()
    {
        var line = NewLine();

        _ = Assert.Throws<ArgumentNullException>(() => line.ApplyTerms(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void ApplyTerms_RejectsABlankUnit(string uom)
    {
        var line = NewLine();

        _ = Assert.Throws<ArgumentException>(() => line.ApplyTerms(Terms() with { Uom = uom }));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void ApplyTerms_RejectsABlankBaseUnit(string uom)
    {
        var line = NewLine();

        _ = Assert.Throws<ArgumentException>(() => line.ApplyTerms(Terms() with { BaseUom = uom }));
    }

    [Fact]
    public void ApplyTerms_RejectsAUnitThatIsTooLong()
    {
        var line = NewLine();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.ApplyTerms(Terms() with { Uom = new string('u', PurchaseOrderLine.UomMaxLength + 1) }));
    }

    [Fact]
    public void ApplyTerms_RejectsABaseUnitThatIsTooLong()
    {
        var line = NewLine();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.ApplyTerms(Terms() with { BaseUom = new string('u', PurchaseOrderLine.UomMaxLength + 1) }));
    }

    private static PurchaseOrderLine NewLine() => new(Guid.NewGuid(), 1, Name, 5m);

    private static PurchaseOrderLineTerms Terms() => new()
    {
        Uom = "PCE",
        BaseUom = "PCE",
        UomConversionFactor = 1m,
        QuantityBaseOrdered = 5m,
        UnitPrice = 2m,
        TaxRate = 22m,
        LineNetAmount = 10m,
        LineTaxAmount = 2.2m,
        LineTotalAmount = 12.2m,
    };
}
