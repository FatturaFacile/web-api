// <copyright file="AddSupplierContractLineCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AddSupplierContractLineCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequiresTheDescriptionThePriceAndTheStart()
    {
        var errors = await _harness.ValidateAsync(new AddSupplierContractLineCommand(Guid.NewGuid(), new SupplierContractLineInput()));

        Assert.Equal(["description", "price_valid_from", "unit_price"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AcceptsAValidLine()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        var input = new SupplierContractLineInput
        {
            SupplierCatalogId = ProcurementOpt.G(catalog.Id),
            Description = Opt.S("Bolts"),
            Uom = Opt.S("PCE"),
            UnitPrice = ProcurementOpt.M(0m),
            TaxRate = ProcurementOpt.M(7.7m),
            CommittedQuantity = ProcurementOpt.M(100m),
            PriceValidFrom = ProcurementOpt.Day("2026-01-01"),
            PriceValidTo = ProcurementOpt.Day("2026-01-01"),
        };

        var errors = await _harness.ValidateAsync(new AddSupplierContractLineCommand(Guid.NewGuid(), input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task ChecksTheRangesTheDecimalsAndTheReferences()
    {
        var input = new SupplierContractLineInput
        {
            SupplierCatalogId = ProcurementOpt.G(Guid.NewGuid()),
            Description = Opt.S(new string('d', 256)),
            Uom = Opt.S(new string('u', 21)),
            UnitPrice = ProcurementOpt.M(-1m),
            TaxRate = ProcurementOpt.M(101m),
            CommittedQuantity = ProcurementOpt.M(0m),
            PriceValidFrom = ProcurementOpt.Day("2026-02-01"),
            PriceValidTo = ProcurementOpt.Day("2026-01-01"),
        };

        var errors = await _harness.ValidateAsync(new AddSupplierContractLineCommand(Guid.NewGuid(), input));

        Assert.Equal(
            ["committed_quantity", "description", "price_valid_to", "supplier_catalog_id", "tax_rate", "uom", "unit_price"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task RejectsTooManyDecimals()
    {
        var input = new SupplierContractLineInput
        {
            Description = Opt.S("Bolts"),
            UnitPrice = ProcurementOpt.M(1.00001m),
            TaxRate = ProcurementOpt.M(7.777m),
            CommittedQuantity = ProcurementOpt.M(1.00001m),
            PriceValidFrom = ProcurementOpt.Day("2026-01-01"),
        };

        var errors = await _harness.ValidateAsync(new AddSupplierContractLineCommand(Guid.NewGuid(), input));

        Assert.Equal(["committed_quantity", "tax_rate", "unit_price"], errors.Keys.Order(StringComparer.Ordinal));
    }
}
