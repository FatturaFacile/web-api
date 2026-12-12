// <copyright file="WavePayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Waves;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON body of the wave release.
/// </summary>
public static class WavePayloads
{
    /// <summary>Reads the body of a wave release.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReleasePickWaveCommand> ReleaseAsync(JsonElement body, IValidator<ReleasePickWaveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReleasePickWaveCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StagingBinId = reader.ReadGuid(body, "staging_bin_id"),
            SalesOrderIds = reader.ReadStringList(body, "sales_order_ids"),
            AssignedPickerUserId = reader.ReadGuid(body, "assigned_picker_user_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
