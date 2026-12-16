// <copyright file="WmsVlmPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.VlmDevices;
using FatturaFacile.Application.Wms.VlmRequests;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the vertical lift forms (lifts and lift requests), reporting values of the wrong type with the
/// validation errors.
/// </summary>
public static class WmsVlmPayload
{
    /// <summary>Reads the registration of a lift.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateVlmDeviceCommand> CreateDeviceAsync(JsonElement body, IValidator<CreateVlmDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateVlmDeviceCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Vendor = reader.ReadString(body, "vendor"),
            EndpointUrl = reader.ReadString(body, "endpoint_url"),
            AuthToken = reader.ReadString(body, "auth_token"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Settings = reader.ReadStructure(body, "settings"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a lift.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateVlmDeviceCommand> UpdateDeviceAsync(Guid id, JsonElement body, IValidator<UpdateVlmDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateVlmDeviceCommand(id)
        {
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Vendor = reader.ReadString(body, "vendor"),
            EndpointUrl = reader.ReadString(body, "endpoint_url"),
            AuthToken = reader.ReadString(body, "auth_token"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Settings = reader.ReadStructure(body, "settings"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a request to a lift.</summary>
    /// <param name="deviceId">The lift.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitVlmRequestCommand> SubmitRequestAsync(Guid deviceId, JsonElement body, IValidator<SubmitVlmRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitVlmRequestCommand(deviceId)
        {
            RequestType = reader.ReadString(body, "request_type"),
            TrayCode = reader.ReadString(body, "tray_code"),
            Bay = reader.ReadInt(body, "bay"),
            PositionCode = reader.ReadString(body, "position_code"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
