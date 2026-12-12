// <copyright file="WmsLoadUnitActionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.LoadUnits;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the load unit operations.
/// </summary>
public static class WmsLoadUnitActionPayload
{
    /// <summary>Reads a pack.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PackLoadUnitCommand> PackAsync(Guid id, JsonElement body, IValidator<PackLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PackLoadUnitCommand(id)
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an unpack.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UnpackLoadUnitCommand> UnpackAsync(Guid id, JsonElement body, IValidator<UnpackLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UnpackLoadUnitCommand(id)
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a nest.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<NestLoadUnitCommand> NestAsync(Guid id, JsonElement body, IValidator<NestLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new NestLoadUnitCommand(id) { TargetLoadUnitId = reader.ReadGuid(body, "target_load_unit_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a move.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MoveLoadUnitCommand> MoveAsync(Guid id, JsonElement body, IValidator<MoveLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MoveLoadUnitCommand(id)
        {
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
            ScannedSourceBarcode = reader.ReadString(body, "scanned_source_barcode"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a merge body.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MergeLoadUnitCommand> MergeAsync(Guid id, JsonElement body, IValidator<MergeLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MergeLoadUnitCommand(id) { TargetLoadUnitId = reader.ReadGuid(body, "target_load_unit_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a seal body.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SealLoadUnitCommand> SealAsync(Guid id, JsonElement body, IValidator<SealLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SealLoadUnitCommand(id) { SealNumber = reader.ReadString(body, "seal_number") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a damage body.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DamageLoadUnitCommand> DamageAsync(Guid id, JsonElement body, IValidator<DamageLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DamageLoadUnitCommand(id) { Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a split body.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SplitLoadUnitCommand> SplitAsync(Guid id, JsonElement body, IValidator<SplitLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SplitLoadUnitCommand(id)
        {
            ContainerType = reader.ReadString(body, "container_type"),
            Lines = reader.ReadArray(body, "lines").Select((item, index) => new SplitLineInput(
                reader.ReadGuid(item, "stock_item_id", Path(index, "stock_item_id")),
                reader.ReadGuid(item, "lot_id", Path(index, "lot_id")),
                reader.ReadDecimal(item, "quantity", Path(index, "quantity")))),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(int index, string field) => $"lines.{index.ToString(CultureInfo.InvariantCulture)}.{field}";
}
