// <copyright file="ProductionMasterDataPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Items;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FluentValidation;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads the bodies of the production master data endpoints.</summary>
public static class ProductionMasterDataPayload
{
    /// <summary>Reads the body of CreateItemCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateItemCommand> ItemAsync(JsonElement body, IValidator<CreateItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateItemCommand
        {
            ItemCode = reader.ReadString(body, "item_code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            ItemType = reader.ReadString(body, "item_type"),
            ProcurementType = reader.ReadString(body, "procurement_type"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            DefaultWarehouseId = reader.ReadGuid(body, "default_warehouse_id"),
            Uom = reader.ReadString(body, "uom"),
            StandardCost = reader.ReadDecimal(body, "standard_cost"),
            SafetyStock = reader.ReadDecimal(body, "safety_stock"),
            MinLotSize = reader.ReadDecimal(body, "min_lot_size"),
            MaxLotSize = reader.ReadDecimal(body, "max_lot_size"),
            LotSizeMultiple = reader.ReadDecimal(body, "lot_size_multiple"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            OriginStatus = reader.ReadString(body, "origin_status"),
            ExwPrice = reader.ReadDecimal(body, "exw_price"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateItemCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateItemCommand> ItemChangeAsync(Guid id, JsonElement body, IValidator<UpdateItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateItemCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            ItemType = reader.ReadString(body, "item_type"),
            ProcurementType = reader.ReadString(body, "procurement_type"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            DefaultWarehouseId = reader.ReadGuid(body, "default_warehouse_id"),
            Uom = reader.ReadString(body, "uom"),
            StandardCost = reader.ReadDecimal(body, "standard_cost"),
            SafetyStock = reader.ReadDecimal(body, "safety_stock"),
            MinLotSize = reader.ReadDecimal(body, "min_lot_size"),
            MaxLotSize = reader.ReadDecimal(body, "max_lot_size"),
            LotSizeMultiple = reader.ReadDecimal(body, "lot_size_multiple"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            OriginStatus = reader.ReadString(body, "origin_status"),
            ExwPrice = reader.ReadDecimal(body, "exw_price"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CreateWorkCenterCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkCenterCommand> WorkCenterAsync(JsonElement body, IValidator<CreateWorkCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkCenterCommand
        {
            WorkCenterCode = reader.ReadString(body, "work_center_code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            DepartmentCode = reader.ReadString(body, "department_code"),
            CapacityHoursPerDay = reader.ReadDecimal(body, "capacity_hours_per_day"),
            EfficiencyRate = reader.ReadDecimal(body, "efficiency_rate"),
            AvailabilityRate = reader.ReadDecimal(body, "availability_rate"),
            HourlyCostRate = reader.ReadDecimal(body, "hourly_cost_rate"),
            HourlyOverheadRate = reader.ReadDecimal(body, "hourly_overhead_rate"),
            HourlySetupCostRate = reader.ReadDecimal(body, "hourly_setup_cost_rate"),
            HourlyMachineRunCostRate = reader.ReadDecimal(body, "hourly_machine_run_cost_rate"),
            OeeTargetPercent = reader.ReadDecimal(body, "oee_target_percent"),
            AvailabilityTargetPercent = reader.ReadDecimal(body, "availability_target_percent"),
            PerformanceTargetPercent = reader.ReadDecimal(body, "performance_target_percent"),
            QualityTargetPercent = reader.ReadDecimal(body, "quality_target_percent"),
            Status = reader.ReadString(body, "status"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ParentWorkCenterId = reader.ReadGuid(body, "parent_work_center_id"),
            WorkingCalendarId = reader.ReadGuid(body, "working_calendar_id"),
            ParallelCapacityUnits = reader.ReadInt(body, "parallel_capacity_units"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            DefaultQueueWaitMinutes = reader.ReadInt(body, "default_queue_wait_minutes"),
            DefaultMoveTimeMinutes = reader.ReadInt(body, "default_move_time_minutes"),
            AlternateWorkCenterIds = reader.ReadStringList(body, "alternate_work_center_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateWorkCenterCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkCenterCommand> WorkCenterChangeAsync(Guid id, JsonElement body, IValidator<UpdateWorkCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkCenterCommand
        {
            Id = id,
            WorkCenterCode = reader.ReadString(body, "work_center_code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            DepartmentCode = reader.ReadString(body, "department_code"),
            CapacityHoursPerDay = reader.ReadDecimal(body, "capacity_hours_per_day"),
            EfficiencyRate = reader.ReadDecimal(body, "efficiency_rate"),
            AvailabilityRate = reader.ReadDecimal(body, "availability_rate"),
            HourlyCostRate = reader.ReadDecimal(body, "hourly_cost_rate"),
            HourlyOverheadRate = reader.ReadDecimal(body, "hourly_overhead_rate"),
            HourlySetupCostRate = reader.ReadDecimal(body, "hourly_setup_cost_rate"),
            HourlyMachineRunCostRate = reader.ReadDecimal(body, "hourly_machine_run_cost_rate"),
            OeeTargetPercent = reader.ReadDecimal(body, "oee_target_percent"),
            AvailabilityTargetPercent = reader.ReadDecimal(body, "availability_target_percent"),
            PerformanceTargetPercent = reader.ReadDecimal(body, "performance_target_percent"),
            QualityTargetPercent = reader.ReadDecimal(body, "quality_target_percent"),
            Status = reader.ReadString(body, "status"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ParentWorkCenterId = reader.ReadGuid(body, "parent_work_center_id"),
            WorkingCalendarId = reader.ReadGuid(body, "working_calendar_id"),
            ParallelCapacityUnits = reader.ReadInt(body, "parallel_capacity_units"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            DefaultQueueWaitMinutes = reader.ReadInt(body, "default_queue_wait_minutes"),
            DefaultMoveTimeMinutes = reader.ReadInt(body, "default_move_time_minutes"),
            AlternateWorkCenterIds = reader.ReadStringList(body, "alternate_work_center_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CreateBomCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBomCommand> BomAsync(JsonElement body, IValidator<CreateBomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBomCommand
        {
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            Name = reader.ReadString(body, "name"),
            BomNumber = reader.ReadString(body, "bom_number"),
            Revision = reader.ReadString(body, "revision"),
            BomType = reader.ReadString(body, "bom_type"),
            BaseQuantity = reader.ReadDecimal(body, "base_quantity"),
            Uom = reader.ReadString(body, "uom"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
            Components = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateBomCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBomCommand> BomChangeAsync(Guid id, JsonElement body, IValidator<UpdateBomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBomCommand
        {
            Id = id,
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            Name = reader.ReadString(body, "name"),
            BomNumber = reader.ReadString(body, "bom_number"),
            Revision = reader.ReadString(body, "revision"),
            BomType = reader.ReadString(body, "bom_type"),
            BaseQuantity = reader.ReadDecimal(body, "base_quantity"),
            Uom = reader.ReadString(body, "uom"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
            Components = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of ReviseBomCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReviseBomCommand> BomRevisionAsync(Guid id, JsonElement body, IValidator<ReviseBomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReviseBomCommand
        {
            Id = id,
            NewRevision = reader.ReadString(body, "new_revision"),
            Reason = reader.ReadString(body, "reason"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            Components = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the component lines.</summary>
    /// <param name="reader">The reader.</param>
    /// <param name="body">The body.</param>
    /// <returns>The lines, when sent.</returns>
    internal static Optional<IReadOnlyList<BomComponentInput>?> Lines(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "components");
        if (!array.HasValue)
        {
            return default;
        }

        IReadOnlyList<BomComponentInput>? lines = array.Value is null ? null : [.. array.Value.Select((line, index) => Line(reader, line, index))];
        return new Optional<IReadOnlyList<BomComponentInput>?>(lines);
    }

    private static BomComponentInput Line(JsonFieldReader reader, JsonElement body, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"components.{index}.");
        return new BomComponentInput
        {
            Action = reader.ReadString(body, "action", prefix + "action"),
            ComponentItemId = reader.ReadGuid(body, "component_item_id", prefix + "component_item_id"),
            QuantityPer = reader.ReadDecimal(body, "quantity_per", prefix + "quantity_per"),
            Sequence = reader.ReadInt(body, "sequence", prefix + "sequence"),
            ScrapPercentage = reader.ReadDecimal(body, "scrap_percentage", prefix + "scrap_percentage"),
            YieldPercentage = reader.ReadDecimal(body, "yield_percentage", prefix + "yield_percentage"),
            IsPhantom = reader.ReadBoolean(body, "is_phantom", prefix + "is_phantom"),
            IssueMethod = reader.ReadString(body, "issue_method", prefix + "issue_method"),
            OperationSequence = reader.ReadInt(body, "operation_sequence", prefix + "operation_sequence"),
            FixedScrapQuantity = reader.ReadDecimal(body, "fixed_scrap_quantity", prefix + "fixed_scrap_quantity"),
            Notes = reader.ReadString(body, "notes", prefix + "notes"),
            SubstituteItemIds = reader.ReadStringList(body, "substitute_item_ids"),
        };
    }
}
