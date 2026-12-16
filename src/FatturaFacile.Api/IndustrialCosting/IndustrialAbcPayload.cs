// <copyright file="IndustrialAbcPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.IndustrialCosting.Matrix;
using FatturaFacile.Application.IndustrialCosting.Wip;
using FluentValidation;

namespace FatturaFacile.Api.IndustrialCosting;

/// <summary>Reads the bodies of the driver sync, activity based costing and inventory valuation endpoints.</summary>
public static class IndustrialAbcPayload
{
    /// <summary>Reads a driver sync.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncDriverVolumesCommand> SyncAsync(JsonElement body, IValidator<SyncDriverVolumesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncDriverVolumesCommand(reader.ReadInt(body, "period_year"), reader.ReadInt(body, "period_month"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new activity pool.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateActivityPoolCommand> CreatePoolAsync(JsonElement body, IValidator<CreateActivityPoolCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateActivityPoolCommand)Pool(reader, body, new CreateActivityPoolCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an activity pool.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateActivityPoolCommand> UpdatePoolAsync(Guid id, JsonElement body, IValidator<UpdateActivityPoolCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateActivityPoolCommand)Pool(reader, body, new UpdateActivityPoolCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the batches to cost.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ComputeAbcCostingCommand> ComputeAsync(JsonElement body, IValidator<ComputeAbcCostingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = Rows(reader, body, "items", "items", (row, prefix) => new AbcItemInput
        {
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            SellingPrice = reader.ReadDecimal(row, "selling_price", prefix + "selling_price"),
            DirectMaterial = reader.ReadDecimal(row, "direct_material", prefix + "direct_material"),
            DirectLabor = reader.ReadDecimal(row, "direct_labor", prefix + "direct_labor"),
            DirectMachine = reader.ReadDecimal(row, "direct_machine", prefix + "direct_machine"),
            SubActivityCost = reader.ReadDecimal(row, "sub_activity_cost", prefix + "sub_activity_cost"),
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            ProductFamily = reader.ReadString(row, "product_family", prefix + "product_family"),
            CustomerId = reader.ReadGuid(row, "customer_id", prefix + "customer_id"),
            LotNumber = reader.ReadString(row, "lot_number", prefix + "lot_number"),
            ProductionOrderId = reader.ReadGuid(row, "production_order_id", prefix + "production_order_id"),
            Consumption = Rows(reader, row, "consumption", prefix + "consumption", (used, path) => new AbcConsumptionInput
            {
                PoolCode = reader.ReadString(used, "pool_code", path + "pool_code"),
                DriverVolume = reader.ReadDecimal(used, "driver_volume", path + "driver_volume"),
            }),
        });
        var command = new ComputeAbcCostingCommand
        {
            AccountingStandard = reader.ReadString(body, "accounting_standard"),
            RunId = reader.ReadGuid(body, "run_id"),
            Persist = reader.ReadBoolean(body, "persist"),
            Items = items,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the items to value.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateWipValuationCommand> ValuationAsync(JsonElement body, IValidator<GenerateWipValuationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var lines = Rows(reader, body, "lines", "lines", (row, prefix) => new WipLineInput
        {
            ItemType = reader.ReadString(row, "item_type", prefix + "item_type"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            CompletionPercentage = reader.ReadDecimal(row, "completion_percentage", prefix + "completion_percentage"),
            DirectCostUnit = reader.ReadDecimal(row, "direct_cost_unit", prefix + "direct_cost_unit"),
            FixedOverheadUnit = reader.ReadDecimal(row, "fixed_overhead_unit", prefix + "fixed_overhead_unit"),
            VariableOverheadUnit = reader.ReadDecimal(row, "variable_overhead_unit", prefix + "variable_overhead_unit"),
            CapacityUtilization = reader.ReadDecimal(row, "capacity_utilization", prefix + "capacity_utilization"),
            AdminCommercialUnit = reader.ReadDecimal(row, "admin_commercial_unit", prefix + "admin_commercial_unit"),
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            ProductLabel = reader.ReadString(row, "product_label", prefix + "product_label"),
            WarehouseId = reader.ReadGuid(row, "warehouse_id", prefix + "warehouse_id"),
        });
        var command = new GenerateWipValuationCommand
        {
            PeriodYear = reader.ReadInt(body, "period_year"),
            PeriodMonth = reader.ReadInt(body, "period_month"),
            AccountingStandard = reader.ReadString(body, "accounting_standard"),
            Lines = lines,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<T> Rows<T>(JsonFieldReader reader, JsonElement body, string name, string errorKey, Func<JsonElement, string, T> read)
    {
        var rows = reader.ReadArray(body, name, errorKey).Value ?? [];
        return [.. rows.Select((row, index) => read(row, string.Create(CultureInfo.InvariantCulture, $"{errorKey}.{index}.")))];
    }

    private static ActivityPoolFields Pool(JsonFieldReader reader, JsonElement body, ActivityPoolFields command) => command with
    {
        CostCenterId = reader.ReadGuid(body, "cost_center_id"),
        Code = reader.ReadString(body, "code"),
        Name = reader.ReadString(body, "name"),
        ActivityType = reader.ReadString(body, "activity_type"),
        DriverId = reader.ReadGuid(body, "driver_id"),
        TotalActivityCost = reader.ReadDecimal(body, "total_activity_cost"),
        TotalDriverVolume = reader.ReadDecimal(body, "total_driver_volume"),
        StandardRatePerDriverUnit = reader.ReadDecimal(body, "standard_rate_per_driver_unit"),
    };
}
