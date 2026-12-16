// <copyright file="WmsPickingTaskPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.InventoryCounts;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the floor picking and count scan routes, reporting values of the wrong type with the
/// validation errors.
/// </summary>
public static class WmsPickingTaskPayload
{
    /// <summary>Reads the batch confirmation of a task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmPickingTaskBatchCommand> ConfirmBatchAsync(Guid id, JsonElement body, IValidator<ConfirmPickingTaskBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmPickingTaskBatchCommand(id) { LineIds = reader.ReadStringList(body, "line_ids") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the confirmation of a stop.</summary>
    /// <param name="lineId">The stop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmPickingTaskLineCommand> ConfirmLineAsync(Guid lineId, JsonElement? body, IValidator<ConfirmPickingTaskLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmPickingTaskLineCommand(lineId) { Quantity = reader.ReadDecimal(JsonBody.OrEmpty(body), "quantity") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a short pick.</summary>
    /// <param name="lineId">The stop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ShortPickingTaskLineCommand> ShortAsync(Guid lineId, JsonElement body, IValidator<ShortPickingTaskLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ShortPickingTaskLineCommand(lineId)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the preview of a short pick.</summary>
    /// <param name="lineId">The stop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPickingShortQuery> PreviewShortAsync(Guid lineId, JsonElement body, IValidator<PreviewPickingShortQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewPickingShortQuery(lineId)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the scan of a stop.</summary>
    /// <param name="lineId">The stop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ScanPickingTaskLineQuery> ScanAsync(Guid lineId, JsonElement body, IValidator<ScanPickingTaskLineQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ScanPickingTaskLineQuery(lineId)
        {
            Step = reader.ReadString(body, "step"),
            Barcode = reader.ReadString(body, "barcode"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a burst of count scans.</summary>
    /// <param name="sessionId">The count.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ScanWmsCountBurstCommand> BurstAsync(Guid sessionId, JsonElement body, IValidator<ScanWmsCountBurstCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sequence = reader.ReadInt(body, "sequence_number").Value;
        var scans = reader.ReadArray(body, "scans").Value;
        var burst = new ScanBurstBody
        {
            DeviceUid = reader.ReadString(body, "device_uid").Value,
            ClientEventUuid = reader.ReadString(body, "client_event_uuid").Value,
            SequenceNumber = sequence,
            ScannedAt = reader.ReadDate(body, "scanned_at").Value,
            BinCode = reader.ReadString(body, "bin_code").Value,
            Mode = reader.ReadString(body, "mode").Value,
            Blind = reader.ReadBoolean(body, "blind").Value,
            Scans = scans is null ? null : [.. scans.Select(scan => ReadEntry(reader, scan))],
        };
        return reader.EnsureTypesAsync(new ScanWmsCountBurstCommand(sessionId, burst), validator, cancellationToken);
    }

    private static ScanBurstEntry ReadEntry(JsonFieldReader reader, JsonElement json) =>
        new()
        {
            Scan = reader.ReadString(json, "scan").Value,
            Quantity = reader.ReadDecimal(json, "quantity").Value,
        };
}
