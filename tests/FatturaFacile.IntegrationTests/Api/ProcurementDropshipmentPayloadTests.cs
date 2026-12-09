// <copyright file="ProcurementDropshipmentPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementDropshipmentPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var ids = Enumerable.Range(0, 4).Select(_ => Guid.NewGuid()).ToArray();
        var body = Json($$"""{ "sales_order_id": "{{ids[0]}}", "supplier_id": "{{ids[1]}}", "expected_delivery_date": "2026-12-20", "currency": " chf ", "exchange_rate": "0.95", "notes": " Fast ", "delivery_address": { "name": " Final ", "street": "Via Roma", "house_number": "1", "postal_code": "6900", "city": "Lugano", "region": "TI", "country_code": "ch", "phone": "+41", "email": "a@b.ch", "delivery_notes": "Back" }, "lines": [ { "sales_order_item_id": "{{ids[2]}}", "supplier_catalog_id": "{{ids[3]}}", "unit_price": "10.5", "uom": "BOX", "base_uom": "PCE", "uom_conversion_factor": 12, "discount_cascade": [10, "5"] } ] }""");

        var command = await DropshipmentPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Equal((ids[0], ids[1], new DateOnly(2026, 12, 20), "chf", 0.95m, "Fast"), (input.SalesOrderId, input.SupplierId, input.ExpectedDeliveryDate, input.Currency, input.ExchangeRate, input.Notes));
        var address = input.DeliveryAddress!;
        Assert.Equal(("Final", "Via Roma", "1", "6900", "Lugano", "TI", "ch", "+41", "a@b.ch", "Back"), (address.Name, address.Street, address.HouseNumber, address.PostalCode, address.City, address.Region, address.CountryCode, address.Phone, address.Email, address.DeliveryNotes));
        var line = Assert.Single(input.Lines!);
        Assert.Equal((ids[2], ids[3], 10.5m, "BOX", "PCE", 12m), (line.SalesOrderItemId, line.SupplierCatalogId, line.UnitPrice, line.Uom, line.BaseUom, line.UomConversionFactor));
        Assert.Equal([10m, 5m], line.DiscountCascade);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await DropshipmentPayload.Parse(default).EnsureAsync(new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Null(input.SalesOrderId);
        Assert.Null(input.SupplierId);
        Assert.Null(input.DeliveryAddress);
        Assert.Null(input.Lines);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await DropshipmentPayload.Parse(Json("[1]")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.SalesOrderId);
        Assert.Null(command.Input.DeliveryAddress);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "sales_order_id": null, "currency": " ", "delivery_address": null, "lines": null }""");

        var command = await DropshipmentPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.SalesOrderId);
        Assert.Null(command.Input.Currency);
        Assert.Null(command.Input.DeliveryAddress);
        Assert.Null(command.Input.Lines);
    }

    [Fact]
    public async Task Parse_AnAddressThatIsAListHasNoParts()
    {
        var command = await DropshipmentPayload.Parse(Json(/*lang=json,strict*/ """{ "delivery_address": [1, 2] }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        var address = command.Input.DeliveryAddress!;
        Assert.Null(address.Street);
        Assert.Null(address.CountryCode);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheHeaderByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "sales_order_id": "x", "supplier_id": "y", "expected_delivery_date": "20/12/2026", "currency": 1, "exchange_rate": "abc", "notes": [], "delivery_address": "Rome", "lines": "x" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipmentPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["currency", "delivery_address", "exchange_rate", "expected_delivery_date", "lines", "notes", "sales_order_id", "supplier_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheAddressAndTheLinesByIndexedField()
    {
        var body = Json(/*lang=json,strict*/ """{ "delivery_address": { "name": 1, "street": 2, "house_number": 3, "postal_code": 4, "city": 5, "region": 6, "country_code": 7, "phone": 8, "email": 9, "delivery_notes": 10 }, "lines": [ { "sales_order_item_id": "x", "supplier_catalog_id": "y", "unit_price": "abc", "uom": 1, "base_uom": 2, "uom_conversion_factor": [], "discount_cascade": "x" } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipmentPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(
            [
                "delivery_address.city", "delivery_address.country_code", "delivery_address.delivery_notes", "delivery_address.email", "delivery_address.house_number", "delivery_address.name", "delivery_address.phone", "delivery_address.postal_code", "delivery_address.region", "delivery_address.street",
                "lines.0.base_uom", "lines.0.discount_cascade", "lines.0.sales_order_item_id", "lines.0.supplier_catalog_id", "lines.0.unit_price", "lines.0.uom", "lines.0.uom_conversion_factor",
            ],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<CreateDropshipmentCommand>;
}
