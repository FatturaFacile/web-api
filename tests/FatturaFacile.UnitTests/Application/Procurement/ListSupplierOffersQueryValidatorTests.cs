// <copyright file="ListSupplierOffersQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierOffersQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("SKU-1", null)]
    [InlineData("SKU-1", "")]
    [InlineData("SKU-1", "1")]
    [InlineData("SKU-1", "0.0001")]
    [InlineData("SKU-1", "12.3456")]
    public async Task Validate_AcceptsASkuWithAnOptionalPositiveQuantity(string sku, string? quantity) =>
        Assert.Empty(await _harness.ValidateAsync(new ListSupplierOffersQuery(sku, quantity)));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Validate_TheSkuIsRequired(string? sku)
    {
        var errors = await _harness.ValidateAsync(new ListSupplierOffersQuery(sku, null));

        Assert.Equal("The sku field is required.", Assert.Single(errors["sku"]));
    }

    [Fact]
    public async Task Validate_TheSkuIsLimitedTo100Characters()
    {
        var errors = await _harness.ValidateAsync(new ListSupplierOffersQuery(new string('x', ListSupplierOffersQueryValidator.SkuMaxLength + 1), null));

        Assert.Equal("The sku field must not be greater than 100 characters.", Assert.Single(errors["sku"]));
    }

    [Theory]
    [InlineData("abc", "The quantity field must be a number.")]
    [InlineData("0", "The quantity field must be greater than 0.")]
    [InlineData("-2", "The quantity field must be greater than 0.")]
    [InlineData("1.23456", "The quantity field must have 0-4 decimal places.")]
    public async Task Validate_TheQuantityIsAPositiveNumberWithUpToFourDecimals(string quantity, string message)
    {
        var errors = await _harness.ValidateAsync(new ListSupplierOffersQuery("SKU-1", quantity));

        Assert.Equal(message, Assert.Single(errors["quantity"]));
    }
}
