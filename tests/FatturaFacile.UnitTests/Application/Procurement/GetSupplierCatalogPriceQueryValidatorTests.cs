// <copyright file="GetSupplierCatalogPriceQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierCatalogPriceQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task AcceptsAnEmptyQueryAndValidValues()
    {
        var empty = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid()));
        var valid = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid(), "12.5", "2026-05-04"));

        Assert.Empty(empty);
        Assert.Empty(valid);
    }

    [Fact]
    public async Task RejectsAQuantityThatIsNotANumber()
    {
        var errors = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid(), "many"));

        Assert.Equal(["The quantity field must be a number."], errors["quantity"]);
    }

    [Fact]
    public async Task RejectsANonPositiveQuantityAndTooManyDecimals()
    {
        var zero = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid(), "0"));
        var decimals = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid(), "1.00001"));

        Assert.Equal(["The quantity field must be greater than 0."], zero["quantity"]);
        Assert.Equal(["The quantity field must have 0-4 decimal places."], decimals["quantity"]);
    }

    [Fact]
    public async Task RejectsADayThatIsNotInTheFormat()
    {
        var errors = await _harness.ValidateAsync(new GetSupplierCatalogPriceQuery(Guid.NewGuid(), null, "04/05/2026"));

        Assert.Equal(["The date field must match the format Y-m-d."], errors["date"]);
    }
}
