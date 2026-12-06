// <copyright file="SalesReturnReceiptPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Returns;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a return receipt request body (every field is optional).
/// </summary>
public sealed class SalesReturnReceiptPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReceiveSalesReturnCommand _template;

    private SalesReturnReceiptPayload(JsonFieldReader reader, ReceiveSalesReturnCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesReturnReceiptPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReceiveSalesReturnCommand(Guid.Empty)
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Items = reader.ReadArray(body, "items").Select((item, index) => ReadLine(reader, item, index)),
        };
        return new SalesReturnReceiptPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReceiveSalesReturnCommand> EnsureTypesAsync(ReceiveSalesReturnCommand command, IValidator<ReceiveSalesReturnCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the receive command.
    /// </summary>
    /// <param name="id">The return to receive.</param>
    /// <returns>The command.</returns>
    public ReceiveSalesReturnCommand ToCommand(Guid id) => _template with { Id = id };

    private static ReceiveLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new ReceiveLineInput(
            reader.ReadGuid(item, "id", key + ".id").Value,
            reader.ReadDecimal(item, "quantity_received", key + ".quantity_received").Value,
            reader.ReadString(item, "condition", key + ".condition").Value,
            reader.ReadBoolean(item, "restock", key + ".restock").Value);
    }
}
