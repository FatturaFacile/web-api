// <copyright file="DraftDeliveryNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request body that creates a draft delivery note (Laravel "CreateDeliveryNoteRequest"): the order, the
/// transport data of the DDT and the order lines to ship.
/// </summary>
public sealed class DraftDeliveryNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateDraftDeliveryNoteCommand _command;

    private DraftDeliveryNotePayload(JsonFieldReader reader, CreateDraftDeliveryNoteCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DraftDeliveryNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var transport = new DeliveryNoteTransport(
            reader.ReadGuid(body, "warehouse_id").Value,
            reader.ReadString(body, "transport_reason").Value,
            reader.ReadString(body, "goods_appearance").Value,
            reader.ReadInt(body, "packages_count").Value,
            reader.ReadDecimal(body, "gross_weight_kg").Value,
            reader.ReadDecimal(body, "net_weight_kg").Value,
            reader.ReadString(body, "carrier_name").Value,
            reader.ReadString(body, "carrier_license_plate").Value,
            reader.ReadDate(body, "departure_time").Value,
            reader.ReadString(body, "shipping_terms").Value,
            reader.ReadString(body, "transport_by").Value,
            reader.ReadString(body, "courier").Value,
            reader.ReadString(body, "tracking_number").Value,
            reader.ReadString(body, "shipping_address").Value,
            reader.ReadBoolean(body, "show_prices").Value,
            reader.ReadString(body, "notes").Value);
        var items = ReadItems(reader, body).Value;
        return new DraftDeliveryNotePayload(reader, new CreateDraftDeliveryNoteCommand(reader.ReadGuid(body, "sales_order_id").Value, items, transport));
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateDraftDeliveryNoteCommand> EnsureTypesAsync(IValidator<CreateDraftDeliveryNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static Optional<IReadOnlyList<DraftDeliveryNoteLine>?> ReadItems(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "items").Select((item, index) =>
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            return new DraftDeliveryNoteLine(
                reader.ReadGuid(item, "sales_order_item_id", key + ".sales_order_item_id").Value,
                reader.ReadDecimal(item, "quantity", key + ".quantity").Value);
        });
}
