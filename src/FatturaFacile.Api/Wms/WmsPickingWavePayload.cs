// <copyright file="WmsPickingWavePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Application.Wms.PickingWaves;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the picking wave forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WmsPickingWavePayload
{
    /// <summary>Reads a wave simulation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPickingWaveDraftQuery> PreviewAsync(JsonElement? body, IValidator<PreviewPickingWaveDraftQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewPickingWaveDraftQuery(Filters(reader, JsonBody.OrEmpty(body)));
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new wave.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePickingWaveCommand> CreateAsync(JsonElement body, IValidator<CreatePickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePickingWaveCommand(Filters(reader, body))
        {
            StagingBinId = reader.ReadGuid(body, "staging_bin_id").Value,
            AssignedUserId = reader.ReadGuid(body, "assigned_user_id").Value,
            PlannedStartAt = reader.ReadDate(body, "planned_start_at").Value,
            Notes = reader.ReadString(body, "notes").Value,
            AutoRelease = reader.ReadBoolean(body, "auto_release").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a wave.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePickingWaveCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdatePickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePickingWaveCommand(id)
        {
            Notes = reader.ReadString(body, "notes"),
            PlannedStartAt = reader.ReadDate(body, "planned_start_at"),
            AssignedUserId = reader.ReadGuid(body, "assigned_user_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the assignment of a wave.</summary>
    /// <param name="id">The wave.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignPickingWaveCommand> AssignAsync(Guid id, JsonElement body, IValidator<AssignPickingWaveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignPickingWaveCommand(id)
        {
            UserId = reader.ReadGuid(body, "user_id").Value,
            CartId = reader.ReadGuid(body, "cart_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PreviewPickingWaveQuery Filters(JsonFieldReader reader, JsonElement json) =>
        new(reader.ReadGuid(json, "rule_id").Value ?? Guid.Empty)
        {
            WarehouseId = reader.ReadGuid(json, "warehouse_id"),
            Strategy = reader.ReadString(json, "strategy"),
            CustomerId = reader.ReadGuid(json, "customer_id"),
            CarrierIds = reader.ReadStringList(json, "carrier_ids"),
            DeliveryDateFrom = reader.ReadDate(json, "delivery_date_from"),
            DeliveryDateTo = reader.ReadDate(json, "delivery_date_to"),
            CutoffTime = reader.ReadString(json, "cutoff_time"),
            ProductCategoryId = reader.ReadGuid(json, "product_category_id"),
            SingleLineOnly = reader.ReadBoolean(json, "single_line_only"),
            ShippingZone = reader.ReadString(json, "shipping_zone"),
            CountryCodes = reader.ReadStringList(json, "country_codes"),
            PostalCodePrefixes = reader.ReadStringList(json, "postal_code_prefixes"),
            DeliveryPriority = reader.ReadString(json, "delivery_priority"),
            MaxOrders = reader.ReadInt(json, "max_orders"),
            MaxLines = reader.ReadInt(json, "max_lines"),
            MaxWeightKg = reader.ReadDecimal(json, "max_weight_kg"),
            SalesOrderIds = reader.ReadStringList(json, "sales_order_ids"),
            CartId = reader.ReadGuid(json, "cart_id"),
        };
}
