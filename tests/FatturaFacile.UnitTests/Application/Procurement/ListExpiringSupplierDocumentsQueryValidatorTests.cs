// <copyright file="ListExpiringSupplierDocumentsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListExpiringSupplierDocumentsQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("30")]
    [InlineData("365")]
    public async Task Validate_AcceptsAnAbsentOrInRangeHorizon(string? days) =>
        Assert.Empty(await _harness.ValidateAsync(new ListExpiringSupplierDocumentsQuery(days)));

    [Theory]
    [InlineData("abc", "The days field must be an integer.")]
    [InlineData("1.5", "The days field must be an integer.")]
    [InlineData("-1", "The days field must be at least 0.")]
    [InlineData("366", "The days field must not be greater than 365.")]
    public async Task Validate_RejectsAHorizonThatIsNotAnIntegerInRange(string days, string message)
    {
        var errors = await _harness.ValidateAsync(new ListExpiringSupplierDocumentsQuery(days));

        Assert.Equal(message, Assert.Single(errors["days"]));
    }
}
