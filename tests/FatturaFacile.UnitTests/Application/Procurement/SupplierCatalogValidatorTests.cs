// <copyright file="SupplierCatalogValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierCatalogValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_RequiresTheSupplierThePartNumberAndTheName()
    {
        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(new SupplierCatalogInput()));

        Assert.Equal(["name", "supplier_id", "supplier_part_number"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_AcceptsAValidEntry()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierCatalogInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            SupplierPartNumber = Opt.S("PN-1"),
            Name = Opt.S("Bolt"),
            Uom = Opt.S("PCE"),
            LeadTimeDays = Opt.I(0),
            MinimumOrderQuantity = ProcurementOpt.M(0.0001m),
            IsActive = Opt.B(true),
        };

        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownSupplier()
    {
        var input = new SupplierCatalogInput { SupplierId = ProcurementOpt.G(Guid.NewGuid()), SupplierPartNumber = Opt.S("PN"), Name = Opt.S("Bolt") };

        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(input));

        Assert.Contains("The selected supplier id is invalid.", errors["supplier_id"]);
    }

    [Fact]
    public async Task Create_RejectsADuplicatePartNumberOfTheSameSupplierOnly()
    {
        var supplier = _harness.AddSupplier("S-1", "One");
        var other = _harness.AddSupplier("S-2", "Two");
        _ = _harness.AddCatalog(supplier.Id, "PN-1");

        var duplicate = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(new SupplierCatalogInput { SupplierId = ProcurementOpt.G(supplier.Id), SupplierPartNumber = Opt.S(" PN-1 "), Name = Opt.S("X") }));
        var otherSupplier = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(new SupplierCatalogInput { SupplierId = ProcurementOpt.G(other.Id), SupplierPartNumber = Opt.S("PN-1"), Name = Opt.S("X") }));

        Assert.Contains("The supplier part number has already been taken.", duplicate["supplier_part_number"]);
        Assert.Empty(otherSupplier);
    }

    [Fact]
    public async Task Create_ChecksLengthsAndRanges()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierCatalogInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            SupplierPartNumber = Opt.S(new string('p', 101)),
            InternalSku = Opt.S(new string('s', 101)),
            Name = Opt.S(new string('n', 256)),
            Description = Opt.S(new string('d', 2001)),
            Uom = Opt.S(new string('u', 21)),
            LeadTimeDays = Opt.I(4000),
            MinimumOrderQuantity = ProcurementOpt.M(1.23456m),
        };

        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(input));

        Assert.Equal(
            ["description", "internal_sku", "lead_time_days", "minimum_order_quantity", "name", "supplier_part_number", "uom"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_RejectsNegativeAndZeroFigures()
    {
        var supplier = _harness.AddSupplier();
        var negative = new SupplierCatalogInput { SupplierId = ProcurementOpt.G(supplier.Id), SupplierPartNumber = Opt.S("A"), Name = Opt.S("A"), LeadTimeDays = Opt.I(-1), MinimumOrderQuantity = ProcurementOpt.M(0m) };

        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(negative));

        Assert.Contains("The lead time days field must be at least 0.", errors["lead_time_days"]);
        Assert.Contains("The minimum order quantity field must be greater than 0.", errors["minimum_order_quantity"]);
    }

    [Fact]
    public async Task Create_RefusesAnExplicitNullOnTheFieldsThatAlwaysHaveAValue()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierCatalogInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            SupplierPartNumber = Opt.S("A"),
            Name = Opt.S("A"),
            Uom = Opt.S(null),
            LeadTimeDays = Opt.I(null),
            MinimumOrderQuantity = ProcurementOpt.M(null),
            IsActive = Opt.B(null),
        };

        var errors = await _harness.ValidateAsync(new CreateSupplierCatalogCommand(input));

        Assert.Equal(["is_active", "lead_time_days", "minimum_order_quantity", "uom"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Update_AcceptsAnEmptyPayload()
    {
        var errors = await _harness.ValidateAsync(new UpdateSupplierCatalogCommand(Guid.NewGuid(), new SupplierCatalogInput()));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Update_ProhibitsTheSupplierAndRefusesBlankRequiredFields()
    {
        var input = new SupplierCatalogInput { SupplierId = ProcurementOpt.G(Guid.NewGuid()), SupplierPartNumber = Opt.S(" "), Name = Opt.S(null) };

        var errors = await _harness.ValidateAsync(new UpdateSupplierCatalogCommand(Guid.NewGuid(), input));

        Assert.Contains("The supplier id field is prohibited.", errors["supplier_id"]);
        Assert.Contains("The supplier part number field must be a string.", errors["supplier_part_number"]);
        Assert.Contains("The name field must be a string.", errors["name"]);
    }

    [Fact]
    public async Task Update_ChecksTheUniquenessAgainstTheOtherEntriesOfTheSupplier()
    {
        var supplier = _harness.AddSupplier();
        var first = _harness.AddCatalog(supplier.Id, "PN-1");
        var second = _harness.AddCatalog(supplier.Id, "PN-2");

        var clash = await _harness.ValidateAsync(new UpdateSupplierCatalogCommand(second.Id, new SupplierCatalogInput { SupplierPartNumber = Opt.S("PN-1") }));
        var same = await _harness.ValidateAsync(new UpdateSupplierCatalogCommand(first.Id, new SupplierCatalogInput { SupplierPartNumber = Opt.S("PN-1") }));
        var unknown = await _harness.ValidateAsync(new UpdateSupplierCatalogCommand(Guid.NewGuid(), new SupplierCatalogInput { SupplierPartNumber = Opt.S("PN-1") }));

        Assert.Contains("The supplier part number has already been taken.", clash["supplier_part_number"]);
        Assert.Empty(same);
        Assert.Empty(unknown);
    }
}
