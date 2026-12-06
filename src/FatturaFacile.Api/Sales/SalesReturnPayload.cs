// <copyright file="SalesReturnPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Returns;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a return request body.
/// </summary>
public sealed class SalesReturnPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateSalesReturnCommand _command;

    private SalesReturnPayload(JsonFieldReader reader, CreateSalesReturnCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesReturnPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSalesReturnCommand
        {
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Date = reader.ReadDateOnly(body, "date"),
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            Items = reader.ReadArray(body, "items").Select((item, index) => ReadLine(reader, item, index)),
        };
        return new SalesReturnPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSalesReturnCommand> EnsureTypesAsync(IValidator<CreateSalesReturnCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static SalesReturnLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new SalesReturnLineInput(
            reader.ReadGuid(item, "delivery_note_item_id", key + ".delivery_note_item_id").Value,
            reader.ReadGuid(item, "invoice_item_id", key + ".invoice_item_id").Value,
            reader.ReadDecimal(item, "quantity", key + ".quantity").Value,
            reader.ReadString(item, "condition", key + ".condition").Value,
            reader.ReadBoolean(item, "restock", key + ".restock").Value);
    }
}
