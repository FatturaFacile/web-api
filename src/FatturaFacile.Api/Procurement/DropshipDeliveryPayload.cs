// <copyright file="DropshipDeliveryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the delivery notice of a dropshipment: delivered_at, delivery_proof_reference, supplier_shipment_reference and
/// the lines (purchase_order_line_id, quantity_delivered).
/// </summary>
public sealed class DropshipDeliveryPayload
{
    private readonly JsonFieldReader _reader;
    private readonly DropshipDeliveryInput _input;

    private DropshipDeliveryPayload(JsonFieldReader reader, DropshipDeliveryInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static DropshipDeliveryPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines");
        var input = new DropshipDeliveryInput
        {
            DeliveredAt = reader.ReadDate(body, "delivered_at").Value,
            DeliveryProofReference = reader.ReadString(body, "delivery_proof_reference").Value,
            SupplierShipmentReference = reader.ReadString(body, "supplier_shipment_reference").Value,
            Lines = lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList(),
        };
        return new DropshipDeliveryPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The dropshipment of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordDropshipmentDeliveryCommand> EnsureAsync(Guid id, IValidator<RecordDropshipmentDeliveryCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RecordDropshipmentDeliveryCommand(id, _input), validator, cancellationToken);

    private static DropshipDeliveryLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new DropshipDeliveryLineInput
        {
            PurchaseOrderLineId = reader.ReadGuid(line, "purchase_order_line_id", key + "purchase_order_line_id").Value,
            QuantityDelivered = reader.ReadDecimal(line, "quantity_delivered", key + "quantity_delivered").Value,
        };
    }
}
