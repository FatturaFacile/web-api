// <copyright file="QuoteDeliveryNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The transport fields of a "delivery note from quote" request body (every field is optional).
/// </summary>
public sealed class QuoteDeliveryNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly QuoteDeliveryNoteRequest _transport;

    private QuoteDeliveryNotePayload(JsonFieldReader reader, QuoteDeliveryNoteRequest transport)
    {
        _reader = reader;
        _transport = transport;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body; an absent body reads as an empty one.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QuoteDeliveryNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var transport = new QuoteDeliveryNoteRequest(
            reader.ReadDecimalList(body, "lines").Value,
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
        return new QuoteDeliveryNotePayload(reader, transport);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ConvertQuoteToDeliveryNoteCommand> EnsureTypesAsync(ConvertQuoteToDeliveryNoteCommand command, IValidator<ConvertQuoteToDeliveryNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the conversion command.
    /// </summary>
    /// <param name="id">The quote to ship.</param>
    /// <returns>The command.</returns>
    public ConvertQuoteToDeliveryNoteCommand ToCommand(Guid id) => new(id, _transport);
}
