// <copyright file="OrderConfirmationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a supplier confirmation request: confirmation_number, confirmed_at, confirmed_delivery_date, notes and the
/// lines (purchase_order_line_id, confirmed_quantity, confirmed_unit_price, confirmed_delivery_date, variance_reason).
/// </summary>
public sealed class OrderConfirmationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly OrderConfirmationInput _input;

    private OrderConfirmationPayload(JsonFieldReader reader, OrderConfirmationInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static OrderConfirmationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines");
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = reader.ReadString(body, "confirmation_number").Value,
            ConfirmedAt = reader.ReadString(body, "confirmed_at").Value,
            ConfirmedDeliveryDate = reader.ReadString(body, "confirmed_delivery_date").Value,
            Notes = reader.ReadString(body, "notes").Value,
            Lines = lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList(),
        };
        return new OrderConfirmationPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordOrderConfirmationCommand> EnsureAsync(Guid id, IValidator<RecordOrderConfirmationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RecordOrderConfirmationCommand(id, _input), validator, cancellationToken);

    private static OrderConfirmationLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new OrderConfirmationLineInput
        {
            PurchaseOrderLineId = reader.ReadGuid(line, "purchase_order_line_id", key + "purchase_order_line_id").Value,
            ConfirmedQuantity = reader.ReadDecimal(line, "confirmed_quantity", key + "confirmed_quantity").Value,
            ConfirmedUnitPrice = reader.ReadDecimal(line, "confirmed_unit_price", key + "confirmed_unit_price").Value,
            ConfirmedDeliveryDate = reader.ReadString(line, "confirmed_delivery_date", key + "confirmed_delivery_date").Value,
            VarianceReason = reader.ReadString(line, "variance_reason", key + "variance_reason").Value,
        };
    }
}
