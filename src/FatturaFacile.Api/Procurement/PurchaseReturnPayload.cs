// <copyright file="PurchaseReturnPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a purchase return request: purchase_receipt_id, supplier_id, return_date, return_type, reason, notes and
/// the lines (purchase_order_line_id, purchase_receipt_line_id, quantity_returned, unit_price, reason).
/// </summary>
public sealed class PurchaseReturnPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReturnInput _input;

    private PurchaseReturnPayload(JsonFieldReader reader, ReturnInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseReturnPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines");
        var input = new ReturnInput
        {
            PurchaseReceiptId = reader.ReadGuid(body, "purchase_receipt_id").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            ReturnDate = reader.ReadDateOnly(body, "return_date").Value,
            ReturnType = reader.ReadString(body, "return_type").Value,
            Reason = reader.ReadString(body, "reason").Value,
            Notes = reader.ReadString(body, "notes").Value,
            Lines = lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList(),
        };
        return new PurchaseReturnPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReturnProcurementGoodsCommand> EnsureAsync(Guid id, IValidator<ReturnProcurementGoodsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReturnProcurementGoodsCommand(id, _input), validator, cancellationToken);

    private static ReturnLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new ReturnLineInput
        {
            PurchaseOrderLineId = reader.ReadGuid(line, "purchase_order_line_id", key + "purchase_order_line_id").Value,
            PurchaseReceiptLineId = reader.ReadGuid(line, "purchase_receipt_line_id", key + "purchase_receipt_line_id").Value,
            QuantityReturned = reader.ReadDecimal(line, "quantity_returned", key + "quantity_returned").Value,
            UnitPrice = reader.ReadDecimal(line, "unit_price", key + "unit_price").Value,
            Reason = reader.ReadString(line, "reason", key + "reason").Value,
        };
    }
}
