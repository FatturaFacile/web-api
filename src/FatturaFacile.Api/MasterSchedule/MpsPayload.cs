// <copyright file="MpsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.MasterSchedule.Buckets;
using FatturaFacile.Application.MasterSchedule.Horizons;
using FatturaFacile.Application.MasterSchedule.Plan;
using FatturaFacile.Application.MasterSchedule.Schedules;
using FluentValidation;

namespace FatturaFacile.Api.MasterSchedule;

/// <summary>Reads the bodies of the master production schedule requests.</summary>
public static class MpsPayload
{
    /// <summary>Reads a horizon.</summary>
    /// <param name="id">The horizon to change.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveMpsHorizonCommand> HorizonAsync(Guid? id, JsonElement body, IValidator<SaveMpsHorizonCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveMpsHorizonCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code").Value,
            Name = reader.ReadString(body, "name").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
            HorizonStart = reader.ReadDateOnly(body, "horizon_start").Value,
            HorizonEnd = reader.ReadDateOnly(body, "horizon_end").Value,
            AnchorDate = reader.ReadDateOnly(body, "anchor_date").Value,
            BucketGranularity = reader.ReadString(body, "bucket_granularity").Value,
            FrozenTimeFenceDays = reader.ReadInt(body, "frozen_time_fence_days").Value,
            SlushyTimeFenceDays = reader.ReadInt(body, "slushy_time_fence_days").Value,
            LiquidTimeFenceDays = reader.ReadInt(body, "liquid_time_fence_days").Value,
            NetDemandConsumptionRule = reader.ReadString(body, "net_demand_consumption_rule").Value,
            ConsumptionBackwardBuckets = reader.ReadInt(body, "consumption_backward_buckets").Value,
            ConsumptionForwardBuckets = reader.ReadInt(body, "consumption_forward_buckets").Value,
            WorkingCalendarId = reader.ReadGuid(body, "working_calendar_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an item schedule.</summary>
    /// <param name="horizonId">The horizon of a new schedule.</param>
    /// <param name="id">The schedule to change.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveMpsScheduleCommand> ScheduleAsync(Guid? horizonId, Guid? id, JsonElement body, IValidator<SaveMpsScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveMpsScheduleCommand
        {
            HorizonId = horizonId,
            Id = id,
            MfgItemId = reader.ReadGuid(body, "mfg_item_id").Value,
            WarehouseId = reader.ReadGuid(body, "warehouse_id").Value,
            LotSizingPolicy = reader.ReadString(body, "lot_sizing_policy").Value,
            FixedOrderQty = reader.ReadDecimal(body, "fixed_order_qty").Value,
            EoqQty = reader.ReadDecimal(body, "eoq_qty").Value,
            PeriodOrderBuckets = reader.ReadInt(body, "period_order_buckets").Value,
            MinimumOrderQty = reader.ReadDecimal(body, "minimum_order_qty").Value,
            OrderMultipleQty = reader.ReadDecimal(body, "order_multiple_qty").Value,
            LeadTimeDays = reader.ReadInt(body, "lead_time_days").Value,
            SafetyStockQty = reader.ReadDecimal(body, "safety_stock_qty").Value,
            InitialOnHandQty = reader.ReadDecimal(body, "initial_on_hand_qty").Value,
            SalesQuotaSharePct = reader.ReadDecimal(body, "sales_quota_share_pct").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a cell edit.</summary>
    /// <param name="bucketId">The bucket.</param>
    /// <param name="managementOverride">Whether the override endpoint was used.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateMpsBucketCommand> CellAsync(Guid bucketId, bool managementOverride, JsonElement body, IValidator<UpdateMpsBucketCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateMpsBucketCommand(
            bucketId,
            reader.ReadString(body, "field").Value,
            reader.ReadDecimal(body, "value").Value,
            reader.ReadBoolean(body, "locked").Value ?? false,
            reader.ReadString(body, "note").Value,
            managementOverride);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an import; the body is optional.</summary>
    /// <param name="horizonId">The horizon.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportMpsDemandCommand> ImportAsync(Guid horizonId, JsonElement? body, IValidator<ImportMpsDemandCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } content
            ? new ImportMpsDemandCommand(
                horizonId,
                reader.ReadString(content, "source").Value,
                reader.ReadBoolean(content, "sync_on_hand").Value ?? true,
                reader.ReadBoolean(content, "recalculate").Value ?? true)
            : new ImportMpsDemandCommand(horizonId, Source: null, SyncOnHand: true, Recalculate: true);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a release; the body is optional.</summary>
    /// <param name="horizonId">The horizon.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReleaseMpsCommand> ReleaseAsync(Guid horizonId, JsonElement? body, IValidator<ReleaseMpsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } content
            ? new ReleaseMpsCommand(horizonId, reader.ReadStringList(content, "schedule_ids").Value, reader.ReadBoolean(content, "acknowledge_warnings").Value ?? false)
            : new ReleaseMpsCommand(horizonId, ScheduleIds: null, AcknowledgeWarnings: false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
