// <copyright file="WmsPalletPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.Pallets;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads pallet consolidation bodies.
/// </summary>
public static class WmsPalletPayload
{
    /// <summary>Reads a plan request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PlanPalletsQuery> PlanAsync(JsonElement body, IValidator<PlanPalletsQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PlanPalletsQuery(Criteria(reader, body));
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a build request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BuildPalletsCommand> BuildAsync(JsonElement body, IValidator<BuildPalletsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BuildPalletsCommand(Criteria(reader, body)) { BinId = reader.ReadGuid(body, "bin_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PalletCriteria Criteria(JsonFieldReader reader, JsonElement body) => new()
    {
        WarehouseId = reader.ReadGuid(body, "warehouse_id"),
        SalesOrderIds = reader.ReadStringList(body, "sales_order_ids"),
        DestinationKeys = reader.ReadStringList(body, "destination_keys"),
        Carrier = reader.ReadString(body, "carrier"),
        GroupBy = reader.ReadString(body, "group_by"),
        ContainerType = reader.ReadString(body, "container_type"),
        MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
        MaxHeightCm = reader.ReadDecimal(body, "max_height_cm"),
    };
}
