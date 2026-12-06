// <copyright file="DropshipmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the request that places the supplier order of a dropship sales order: sales_order_id, supplier_id,
/// expected_delivery_date, currency, exchange_rate, notes, delivery_address (name, street, house_number, postal_code, city,
/// region, country_code, phone, email, delivery_notes) and the lines (sales_order_item_id, supplier_catalog_id, unit_price,
/// uom, base_uom, uom_conversion_factor, discount_cascade).
/// </summary>
public sealed class DropshipmentPayload
{
    private const string AddressKey = "delivery_address.";

    private readonly JsonFieldReader _reader;
    private readonly DropshipmentInput _input;

    private DropshipmentPayload(JsonFieldReader reader, DropshipmentInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static DropshipmentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var address = reader.ReadStructure(body, "delivery_address").Value;
        var lines = reader.ReadArray(body, "lines");
        var input = new DropshipmentInput
        {
            SalesOrderId = reader.ReadGuid(body, "sales_order_id").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date").Value,
            Currency = reader.ReadString(body, "currency").Value,
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate").Value,
            Notes = reader.ReadString(body, "notes").Value,
            DeliveryAddress = address is { } element ? ReadAddress(reader, element) : null,
            Lines = lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList(),
        };
        return new DropshipmentPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateDropshipmentCommand> EnsureAsync(IValidator<CreateDropshipmentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateDropshipmentCommand(_input), validator, cancellationToken);

    private static DropshipAddressInput ReadAddress(JsonFieldReader reader, JsonElement address) => new()
    {
        Name = reader.ReadString(address, "name", AddressKey + "name").Value,
        Street = reader.ReadString(address, "street", AddressKey + "street").Value,
        HouseNumber = reader.ReadString(address, "house_number", AddressKey + "house_number").Value,
        PostalCode = reader.ReadString(address, "postal_code", AddressKey + "postal_code").Value,
        City = reader.ReadString(address, "city", AddressKey + "city").Value,
        Region = reader.ReadString(address, "region", AddressKey + "region").Value,
        CountryCode = reader.ReadString(address, "country_code", AddressKey + "country_code").Value,
        Phone = reader.ReadString(address, "phone", AddressKey + "phone").Value,
        Email = reader.ReadString(address, "email", AddressKey + "email").Value,
        DeliveryNotes = reader.ReadString(address, "delivery_notes", AddressKey + "delivery_notes").Value,
    };

    private static DropshipLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new DropshipLineInput
        {
            SalesOrderItemId = reader.ReadGuid(line, "sales_order_item_id", key + "sales_order_item_id").Value,
            SupplierCatalogId = reader.ReadGuid(line, "supplier_catalog_id", key + "supplier_catalog_id").Value,
            UnitPrice = reader.ReadDecimal(line, "unit_price", key + "unit_price").Value,
            Uom = reader.ReadString(line, "uom", key + "uom").Value,
            BaseUom = reader.ReadString(line, "base_uom", key + "base_uom").Value,
            UomConversionFactor = reader.ReadDecimal(line, "uom_conversion_factor", key + "uom_conversion_factor").Value,
            DiscountCascade = reader.ReadDecimalList(line, "discount_cascade", key + "discount_cascade").Value,
        };
    }
}
