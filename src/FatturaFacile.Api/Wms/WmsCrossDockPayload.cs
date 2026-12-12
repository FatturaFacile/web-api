// <copyright file="WmsCrossDockPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.CrossDocks;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the cross-dock forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WmsCrossDockPayload
{
    /// <summary>Reads a new order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCrossDockOrderCommand> CreateAsync(JsonElement body, IValidator<CreateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCrossDockOrderCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            InboundReference = reader.ReadString(body, "inbound_reference"),
            OutboundReference = reader.ReadString(body, "outbound_reference"),
            InboundDoorId = reader.ReadGuid(body, "inbound_door_id"),
            OutboundDoorId = reader.ReadGuid(body, "outbound_door_id"),
            PlannedInboundAt = reader.ReadDate(body, "planned_inbound_at"),
            PlannedOutboundAt = reader.ReadDate(body, "planned_outbound_at"),
            Notes = reader.ReadString(body, "notes"),
            Lines = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCrossDockOrderCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCrossDockOrderCommand(id)
        {
            InboundReference = reader.ReadString(body, "inbound_reference"),
            OutboundReference = reader.ReadString(body, "outbound_reference"),
            InboundDoorId = reader.ReadGuid(body, "inbound_door_id"),
            OutboundDoorId = reader.ReadGuid(body, "outbound_door_id"),
            PlannedInboundAt = reader.ReadDate(body, "planned_inbound_at"),
            PlannedOutboundAt = reader.ReadDate(body, "planned_outbound_at"),
            Notes = reader.ReadString(body, "notes"),
            Lines = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the received quantities.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveCrossDockOrderCommand> ReceiveAsync(Guid id, JsonElement body, IValidator<ReceiveCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveCrossDockOrderCommand(id) { Lines = Quantities(reader, body, "quantity") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the matched quantities.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AllocateCrossDockOrderCommand> AllocateAsync(Guid id, JsonElement body, IValidator<AllocateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AllocateCrossDockOrderCommand(id) { Lines = Quantities(reader, body, "outbound_quantity") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(int index, string field) => $"lines.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static Optional<IReadOnlyList<CrossDockLineInput>?> Lines(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "lines").Select((item, index) => new CrossDockLineInput(
            reader.ReadGuid(item, "stock_item_id", Path(index, "stock_item_id")),
            reader.ReadDecimal(item, "inbound_quantity", Path(index, "inbound_quantity")),
            reader.ReadDecimal(item, "outbound_quantity", Path(index, "outbound_quantity"))));

    private static Optional<IReadOnlyList<CrossDockQuantityInput>?> Quantities(JsonFieldReader reader, JsonElement body, string field) =>
        reader.ReadArray(body, "lines").Select((item, index) => new CrossDockQuantityInput(
            reader.ReadGuid(item, "line_id", Path(index, "line_id")),
            reader.ReadDecimal(item, field, Path(index, field))));
}
