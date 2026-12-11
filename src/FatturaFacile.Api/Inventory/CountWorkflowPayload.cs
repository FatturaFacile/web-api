// <copyright file="CountWorkflowPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.CountPlans;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the count workflow commands from request bodies.
/// </summary>
public static class CountWorkflowPayload
{
    /// <summary>
    /// Reads the body of the approval of a level.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <param name="level">The approval level.</param>
    /// <returns>The command.</returns>
    public static ApproveInventoryCountLevelCommand Approve(JsonElement body, JsonFieldReader reader, Guid id, int level)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ApproveInventoryCountLevelCommand(id, level)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
        };
    }

    /// <summary>
    /// Reads the body of the rejection of a level.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <param name="level">The approval level.</param>
    /// <returns>The command.</returns>
    public static RejectInventoryCountLevelCommand Reject(JsonElement body, JsonFieldReader reader, Guid id, int level)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RejectInventoryCountLevelCommand(id, level)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
        };
    }

    /// <summary>
    /// Reads the body of an assignment.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static AssignInventoryCountCommand Assign(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AssignInventoryCountCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
        };
    }

    /// <summary>
    /// Reads the body of a freeze.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static FreezeInventoryCountCommand Freeze(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new FreezeInventoryCountCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
        };
    }

    /// <summary>
    /// Reads the body of the release of a freeze.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static UnfreezeInventoryCountCommand Unfreeze(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UnfreezeInventoryCountCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
        };
    }

    /// <summary>
    /// Reads the body of one recorded count.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static RecordInventoryCountCommand Record(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RecordInventoryCountCommand(id)
        {
            SessionLineId = reader.ReadGuid(body, "session_line_id"),
            CountedQuantity = reader.ReadDecimal(body, "counted_quantity"),
            ClientEntryId = reader.ReadGuid(body, "client_entry_id"),
            DeviceId = reader.ReadString(body, "device_id"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body of a batch of counts.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static RecordInventoryCountBatchCommand Batch(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var entries = reader.ReadArray(body, "entries");
        return new RecordInventoryCountBatchCommand(id)
        {
            DeviceId = reader.ReadString(body, "device_id"),
            Entries = entries.HasValue && entries.Value is not null
                ? new Optional<IReadOnlyList<CountEntryInput>?>([.. entries.Value.Select((entry, index) => Entry(entry, index, reader))])
                : default,
        };
    }

    /// <summary>
    /// Reads the body of a recount request.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The session.</param>
    /// <returns>The command.</returns>
    public static RecountInventoryCountCommand Recount(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RecountInventoryCountCommand(id) { LineIds = reader.ReadStringList(body, "line_ids") };
    }

    /// <summary>
    /// Reads the body of the creation of a cycle count plan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateCycleCountPlanCommand Plan(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateCycleCountPlanCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            Name = reader.ReadString(body, "name"),
            AbcClass = reader.ReadString(body, "abc_class"),
            IntervalDays = reader.ReadInt(body, "interval_days"),
            FreezesStock = reader.ReadBoolean(body, "freezes_stock"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            NextRunOn = reader.ReadDateOnly(body, "next_run_on"),
        };
    }

    /// <summary>
    /// Reads the body of the change of a cycle count plan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The plan.</param>
    /// <returns>The command.</returns>
    public static UpdateCycleCountPlanCommand UpdatePlan(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateCycleCountPlanCommand(id)
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            Name = reader.ReadString(body, "name"),
            AbcClass = reader.ReadString(body, "abc_class"),
            IntervalDays = reader.ReadInt(body, "interval_days"),
            FreezesStock = reader.ReadBoolean(body, "freezes_stock"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            NextRunOn = reader.ReadDateOnly(body, "next_run_on"),
        };
    }

    /// <summary>
    /// Reads the body of the generation of the A/B/C plans of a warehouse.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static GenerateCycleCountPlansCommand GeneratePlans(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GenerateCycleCountPlansCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            FreezesStock = reader.ReadBoolean(body, "freezes_stock"),
        };
    }

    private static CountEntryInput Entry(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "entries." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new CountEntryInput(
            reader.ReadGuid(element, "client_entry_id", prefix + "client_entry_id"),
            reader.ReadGuid(element, "session_line_id", prefix + "session_line_id"),
            reader.ReadDecimal(element, "counted_quantity", prefix + "counted_quantity"),
            reader.ReadString(element, "notes", prefix + "notes"));
    }
}
