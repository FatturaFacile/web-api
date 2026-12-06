// <copyright file="AddSupplierPriceCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AddSupplierPriceCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequiresThePriceAndTheStart()
    {
        var errors = await _harness.ValidateAsync(new AddSupplierPriceCommand(Guid.NewGuid(), new SupplierPriceInput()));

        Assert.Equal(["unit_price", "valid_from"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AcceptsAValidPrice()
    {
        var input = new SupplierPriceInput { Currency = Opt.S("chf"), MinQuantity = ProcurementOpt.M(10m), UnitPrice = ProcurementOpt.M(0m), ValidFrom = ProcurementOpt.Day("2026-01-01"), ValidTo = ProcurementOpt.Day("2026-01-01") };

        var errors = await _harness.ValidateAsync(new AddSupplierPriceCommand(Guid.NewGuid(), input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task ChecksTheCurrencyTheFiguresAndThePeriod()
    {
        var input = new SupplierPriceInput { Currency = Opt.S("EU"), MinQuantity = ProcurementOpt.M(0m), UnitPrice = ProcurementOpt.M(-1m), ValidFrom = ProcurementOpt.Day("2026-02-01"), ValidTo = ProcurementOpt.Day("2026-01-01") };

        var errors = await _harness.ValidateAsync(new AddSupplierPriceCommand(Guid.NewGuid(), input));

        Assert.Equal(["currency", "min_quantity", "unit_price", "valid_to"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task RejectsMoreThanFourDecimals()
    {
        var input = new SupplierPriceInput { MinQuantity = ProcurementOpt.M(1.00001m), UnitPrice = ProcurementOpt.M(1.00001m), ValidFrom = ProcurementOpt.Day("2026-01-01") };

        var errors = await _harness.ValidateAsync(new AddSupplierPriceCommand(Guid.NewGuid(), input));

        Assert.Contains("The min quantity field must have 0-4 decimal places.", errors["min_quantity"]);
        Assert.Contains("The unit price field must have 0-4 decimal places.", errors["unit_price"]);
    }
}
