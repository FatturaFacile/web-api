// <copyright file="RfqPayloadReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the parts the RFQ payloads share: identifier lists, evaluation weights and RFQ lines.
/// </summary>
public static class RfqPayloadReader
{
    /// <summary>
    /// Reads a list of UUIDs (an item that is not a UUID becomes <see cref="Guid.Empty"/>, which the validator rejects).
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The identifiers, or <see langword="null"/> when the field is absent or null.</returns>
    public static IReadOnlyList<Guid>? Guids(JsonFieldReader reader, JsonElement body, string name)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var values = reader.ReadStringList(body, name).Value;
        return values is null ? null : [.. values.Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty)];
    }

    /// <summary>
    /// Reads the evaluation weights.
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="withPayment">Whether the payment terms weight is read.</param>
    /// <returns>The weights, or <see langword="null"/> when the field is absent or null.</returns>
    public static RfqWeightsInput? Weights(JsonFieldReader reader, JsonElement body, bool withPayment)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (reader.ReadStructure(body, "evaluation_weights").Value is not { } weights)
        {
            return null;
        }

        var payment = withPayment ? reader.ReadInt(weights, "payment_terms_weight", "evaluation_weights.payment_terms_weight").Value : null;
        return new RfqWeightsInput(
            reader.ReadInt(weights, "price_weight", "evaluation_weights.price_weight").Value,
            reader.ReadInt(weights, "lead_time_weight", "evaluation_weights.lead_time_weight").Value,
            reader.ReadInt(weights, "supplier_rating_weight", "evaluation_weights.supplier_rating_weight").Value,
            payment);
    }

    /// <summary>
    /// Reads the lines of an RFQ.
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="withRequiredBy">Whether "required_by_date" is accepted as the delivery day when "requested_delivery_date" is absent.</param>
    /// <returns>The lines, or <see langword="null"/> when the field is absent or null.</returns>
    public static IReadOnlyList<RfqLineInput>? Lines(JsonFieldReader reader, JsonElement body, bool withRequiredBy)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var items = reader.ReadArray(body, "lines").Value;
        return items is null ? null : [.. items.Select((item, index) => Line(reader, item, index, withRequiredBy))];
    }

    private static RfqLineInput Line(JsonFieldReader reader, JsonElement item, int index, bool withRequiredBy)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        var requested = reader.ReadDateOnly(item, "requested_delivery_date", key + "requested_delivery_date").Value;
        if (requested is null && withRequiredBy)
        {
            requested = reader.ReadDateOnly(item, "required_by_date", key + "required_by_date").Value;
        }

        return new RfqLineInput
        {
            SourceRequisitionLineId = reader.ReadGuid(item, "source_requisition_line_id", key + "source_requisition_line_id").Value,
            ItemId = reader.ReadGuid(item, "item_id", key + "item_id").Value,
            CustomItemCode = reader.ReadString(item, "custom_item_code", key + "custom_item_code").Value,
            InternalSku = reader.ReadString(item, "internal_sku", key + "internal_sku").Value,
            Description = reader.ReadString(item, "description", key + "description").Value,
            TechnicalSpecifications = reader.ReadString(item, "technical_specifications", key + "technical_specifications").Value,
            Quantity = reader.ReadDecimal(item, "quantity", key + "quantity").Value,
            Uom = reader.ReadString(item, "unit_of_measure", key + "unit_of_measure").Value ?? reader.ReadString(item, "uom", key + "uom").Value,
            TargetUnitPrice = reader.ReadDecimal(item, "target_unit_price", key + "target_unit_price").Value,
            RequestedDeliveryDate = requested,
        };
    }
}
