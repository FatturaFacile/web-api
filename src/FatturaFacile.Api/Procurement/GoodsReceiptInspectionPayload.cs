// <copyright file="GoodsReceiptInspectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the quality inspection of a goods receipt: the results of the receipt lines.
/// </summary>
public sealed class GoodsReceiptInspectionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly InspectionInput _input;

    private GoodsReceiptInspectionPayload(JsonFieldReader reader, InspectionInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body; values of the wrong type are remembered and reported with the rule violations.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static GoodsReceiptInspectionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var results = reader.ReadArray(body, "results");
        var input = new InspectionInput
        {
            Results = results.Value?.Select((result, index) => ReadResult(reader, result, index)).ToList(),
        };
        return new GoodsReceiptInspectionPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The receipt of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<InspectGoodsReceiptCommand> EnsureAsync(Guid id, IValidator<InspectGoodsReceiptCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new InspectGoodsReceiptCommand(id, _input), validator, cancellationToken);

    private static InspectionResultInput ReadResult(JsonFieldReader reader, JsonElement result, int index)
    {
        var key = "results." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new InspectionResultInput
        {
            PurchaseReceiptLineId = reader.ReadGuid(result, "purchase_receipt_line_id", key + "purchase_receipt_line_id").Value,
            QuantityReleased = reader.ReadDecimal(result, "quantity_released", key + "quantity_released").Value,
            Notes = reader.ReadString(result, "notes", key + "notes").Value,
        };
    }
}
