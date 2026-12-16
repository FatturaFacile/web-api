// <copyright file="IndustrialCostingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.IndustrialCosting.CostCenters;
using FatturaFacile.Application.IndustrialCosting.Drivers;
using FatturaFacile.Application.IndustrialCosting.Matrix;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FluentValidation;

namespace FatturaFacile.Api.IndustrialCosting;

/// <summary>Reads the bodies of the industrial costing endpoints, keeping the difference between a missing and a null field.</summary>
public static class IndustrialCostingPayload
{
    /// <summary>Reads a new cost center.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIndustrialCostCenterCommand> CreateCenterAsync(JsonElement body, IValidator<CreateIndustrialCostCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateIndustrialCostCenterCommand)Center(reader, body, new CreateIndustrialCostCenterCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a cost center.</summary>
    /// <param name="id">The center.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateIndustrialCostCenterCommand> UpdateCenterAsync(Guid id, JsonElement body, IValidator<UpdateIndustrialCostCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateIndustrialCostCenterCommand)Center(reader, body, new UpdateIndustrialCostCenterCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new driver.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateAllocationDriverCommand> CreateDriverAsync(JsonElement body, IValidator<CreateAllocationDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateAllocationDriverCommand)Driver(reader, body, new CreateAllocationDriverCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a driver.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAllocationDriverCommand> UpdateDriverAsync(Guid id, JsonElement body, IValidator<UpdateAllocationDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateAllocationDriverCommand)Driver(reader, body, new UpdateAllocationDriverCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cells of a period.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveDriverMatrixCommand> MatrixAsync(JsonElement body, IValidator<SaveDriverMatrixCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var cells = Rows(reader, body, "cells", (row, prefix) => new DriverMatrixCellInput
        {
            SourceCostCenterId = reader.ReadGuid(row, "source_cost_center_id", prefix + "source_cost_center_id"),
            TargetCostCenterId = reader.ReadGuid(row, "target_cost_center_id", prefix + "target_cost_center_id"),
            DriverId = reader.ReadGuid(row, "driver_id", prefix + "driver_id"),
            DriverQuantity = reader.ReadDecimal(row, "driver_quantity", prefix + "driver_quantity"),
            AllocationPercentage = reader.ReadDecimal(row, "allocation_percentage", prefix + "allocation_percentage"),
            IsOverride = reader.ReadBoolean(row, "is_override", prefix + "is_override"),
        });
        var command = new SaveDriverMatrixCommand
        {
            PeriodYear = reader.ReadInt(body, "period_year"),
            PeriodMonth = reader.ReadInt(body, "period_month"),
            Cells = cells,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a simulation or a period close.</summary>
    /// <param name="close">Whether the period is closed.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExecuteAllocationRunCommand> RunAsync(bool close, JsonElement body, IValidator<ExecuteAllocationRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var hours = Rows(reader, body, "hours", (row, prefix) => new CenterHoursInput
        {
            CostCenterId = reader.ReadGuid(row, "cost_center_id", prefix + "cost_center_id"),
            ActualHours = reader.ReadDecimal(row, "actual_hours", prefix + "actual_hours"),
            StandardHoursAllowed = reader.ReadDecimal(row, "standard_hours_allowed", prefix + "standard_hours_allowed"),
        });
        var command = new ExecuteAllocationRunCommand
        {
            Close = close,
            PeriodYear = reader.ReadInt(body, "period_year"),
            PeriodMonth = reader.ReadInt(body, "period_month"),
            AccountingStandard = reader.ReadString(body, "accounting_standard"),
            AllocationMethod = reader.ReadString(body, "allocation_method"),
            CollectFromErp = reader.ReadBoolean(body, "collect_from_erp"),
            Hours = hours,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<T> Rows<T>(JsonFieldReader reader, JsonElement body, string name, Func<JsonElement, string, T> read)
    {
        var rows = reader.ReadArray(body, name).Value ?? [];
        return [.. rows.Select((row, index) => read(row, string.Create(CultureInfo.InvariantCulture, $"{name}.{index}.")))];
    }

    private static CostCenterFields Center(JsonFieldReader reader, JsonElement body, CostCenterFields command) => command with
    {
        ParentId = reader.ReadGuid(body, "parent_id"),
        Code = reader.ReadString(body, "code"),
        Name = reader.ReadString(body, "name"),
        Description = reader.ReadString(body, "description"),
        Category = reader.ReadString(body, "category"),
        SubCategory = reader.ReadString(body, "sub_category"),
        AllocationOrder = reader.ReadInt(body, "allocation_order"),
        CapacityNormalHours = reader.ReadDecimal(body, "capacity_normal_hours"),
        CapacityPracticalHours = reader.ReadDecimal(body, "capacity_practical_hours"),
        FixedCostPool = reader.ReadDecimal(body, "fixed_cost_pool"),
        VariableCostPool = reader.ReadDecimal(body, "variable_cost_pool"),
        KalkulatorischeDepreciationDelta = reader.ReadDecimal(body, "kalkulatorische_depreciation_delta"),
        KalkulatorischeInterestRate = reader.ReadDecimal(body, "kalkulatorische_interest_rate"),
        InvestedCapitalBase = reader.ReadDecimal(body, "invested_capital_base"),
        StandardHourlyRate = reader.ReadDecimal(body, "standard_hourly_rate"),
        MesMachineCenterId = reader.ReadGuid(body, "mes_machine_center_id"),
        GlAccountPrefix = reader.ReadString(body, "gl_account_prefix"),
        IsActive = reader.ReadBoolean(body, "is_active"),
    };

    private static AllocationDriverFields Driver(JsonFieldReader reader, JsonElement body, AllocationDriverFields command) => command with
    {
        Code = reader.ReadString(body, "code"),
        Name = reader.ReadString(body, "name"),
        UnitOfMeasure = reader.ReadString(body, "unit_of_measure"),
        SourceModule = reader.ReadString(body, "source_module"),
        DriverType = reader.ReadString(body, "driver_type"),
    };
}
