// <copyright file="CreateDropshipmentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateDropshipmentCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAMinimalRequest() => Assert.Empty(await Keys(Valid()));

    [Fact]
    public async Task Validate_AcceptsAFullRequest()
    {
        var input = Valid() with
        {
            ExpectedDeliveryDate = new DateOnly(2026, 12, 20),
            Currency = "CHF",
            ExchangeRate = 0.95m,
            Notes = new string('n', 2000),
            DeliveryAddress = new DropshipAddressInput
            {
                Name = new string('a', 190),
                Street = new string('s', 190),
                HouseNumber = new string('h', 20),
                PostalCode = new string('p', 20),
                City = new string('c', 120),
                Region = new string('r', 60),
                CountryCode = "CH",
                Phone = new string('1', 40),
                Email = "customer@example.com",
                DeliveryNotes = new string('d', 1000),
            },
            Lines =
            [
                new DropshipLineInput { SalesOrderItemId = Guid.NewGuid(), SupplierCatalogId = Guid.NewGuid(), UnitPrice = 0m, Uom = new string('u', 20), BaseUom = new string('b', 20), UomConversionFactor = 0.5m, DiscountCascade = [0m, 100m, 10.5m] },
            ],
        };

        Assert.Empty(await Keys(input));
    }

    [Fact]
    public async Task Validate_RequiresTheSalesOrderTheSupplierAndTheAddress()
    {
        var keys = await Keys(new DropshipmentInput());

        Assert.Equal(["delivery_address", "delivery_address.city", "delivery_address.country_code", "delivery_address.postal_code", "delivery_address.street", "sales_order_id", "supplier_id"], keys);
    }

    [Fact]
    public async Task Validate_RequiresTheMandatoryPartsOfTheAddress()
    {
        var keys = await Keys(Valid() with { DeliveryAddress = new DropshipAddressInput() });

        Assert.Equal(["delivery_address.city", "delivery_address.country_code", "delivery_address.postal_code", "delivery_address.street"], keys);
    }

    [Fact]
    public async Task Validate_ChecksTheLengthsAndTheFormatOfTheAddress()
    {
        var address = new DropshipAddressInput
        {
            Name = new string('a', 191),
            Street = new string('s', 191),
            HouseNumber = new string('h', 21),
            PostalCode = new string('p', 21),
            City = new string('c', 121),
            Region = new string('r', 61),
            CountryCode = "CHE",
            Phone = new string('1', 41),
            Email = "not-an-email",
            DeliveryNotes = new string('d', 1001),
        };

        var keys = await Keys(Valid() with { DeliveryAddress = address });

        Assert.Equal(
            ["delivery_address.city", "delivery_address.country_code", "delivery_address.delivery_notes", "delivery_address.email", "delivery_address.house_number", "delivery_address.name", "delivery_address.phone", "delivery_address.postal_code", "delivery_address.region", "delivery_address.street"],
            keys);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("C")]
    public async Task Validate_TheCurrencyHasThreeLetters(string currency)
    {
        var keys = await Keys(Valid() with { Currency = currency });

        Assert.Equal(["currency"], keys);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Validate_TheExchangeRateMustBePositive(int rate)
    {
        var keys = await Keys(Valid() with { ExchangeRate = rate });

        Assert.Equal(["exchange_rate"], keys);
    }

    [Fact]
    public async Task Validate_TheNotesAreBounded()
    {
        var keys = await Keys(Valid() with { Notes = new string('n', 2001) });

        Assert.Equal(["notes"], keys);
    }

    [Fact]
    public async Task Validate_ChecksTheLines()
    {
        var input = Valid() with
        {
            Lines =
            [
                new DropshipLineInput(),
                new DropshipLineInput { SalesOrderItemId = Guid.NewGuid(), UnitPrice = -1m, Uom = new string('u', 21), BaseUom = new string('b', 21), UomConversionFactor = 0m, DiscountCascade = [-1m, 101m, 50m] },
            ],
        };

        var keys = await Keys(input);

        Assert.Equal(["lines.0.sales_order_item_id", "lines.1.base_uom", "lines.1.discount_cascade.0", "lines.1.discount_cascade.1", "lines.1.unit_price", "lines.1.uom", "lines.1.uom_conversion_factor"], keys);
    }

    private static DropshipAddressInput Address() => new() { Street = "Via Roma", PostalCode = "6900", City = "Lugano", CountryCode = "CH" };

    private static DropshipmentInput Valid() => new() { SalesOrderId = Guid.NewGuid(), SupplierId = Guid.NewGuid(), DeliveryAddress = Address() };

    private async Task<string[]> Keys(DropshipmentInput input) =>
        [.. (await _harness.ValidateAsync(new CreateDropshipmentCommand(input))).Keys.Order(StringComparer.Ordinal)];
}
