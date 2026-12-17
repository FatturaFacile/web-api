// <copyright file="CmmsPlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Application.Cmms.SpareParts;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Cmms;

/// <summary>Reads the bodies of the maintenance plan and spare part requests.</summary>
public static class CmmsPlanPayload
{
    /// <summary>Reads the body of a new plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CreateCmmsPlanCommand Create(JsonElement body, IValidator<CreateCmmsPlanCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(Plan(new CreateCmmsPlanCommand(), reader, body), validator);
    }

    /// <summary>Reads the body of a plan change.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static UpdateCmmsPlanCommand Update(Guid id, JsonElement body, IValidator<UpdateCmmsPlanCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(Plan(new UpdateCmmsPlanCommand { Id = id }, reader, body), validator);
    }

    /// <summary>Reads the body of a new spare part.</summary>
    /// <param name="assetId">The asset of the route, else the one of the body is read.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CreateCmmsSparePartCommand CreateSparePart(Guid? assetId, JsonElement body, IValidator<CreateCmmsSparePartCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCmmsSparePartCommand
        {
            AssetId = assetId ?? reader.ReadGuid(body, "asset_id").Value,
            ProductId = reader.ReadGuid(body, "product_id").Value,
        };
        return reader.EnsureTypes(SparePart(command, reader, body), validator);
    }

    /// <summary>Reads the body of a spare part change.</summary>
    /// <param name="id">The spare part.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static UpdateCmmsSparePartCommand UpdateSparePart(Guid id, JsonElement body, IValidator<UpdateCmmsSparePartCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(SparePart(new UpdateCmmsSparePartCommand { Id = id }, reader, body), validator);
    }

    private static T Plan<T>(T command, JsonFieldReader reader, JsonElement body)
        where T : CmmsPlanFields => command with
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            AssetId = reader.ReadGuid(body, "asset_id"),
            TriggerType = reader.ReadString(body, "trigger_type"),
            TimeInterval = reader.ReadInt(body, "time_interval"),
            TimeUnit = reader.ReadString(body, "time_unit"),
            UsageInterval = reader.ReadDecimal(body, "usage_interval"),
            AdvanceNoticeDays = reader.ReadInt(body, "advance_notice_days"),
            ToleranceDays = reader.ReadInt(body, "tolerance_days"),
            EstimatedDurationMinutes = reader.ReadInt(body, "estimated_duration_minutes"),
            RequiredSkills = reader.ReadStringList(body, "required_skills"),
            SafetyInstructions = reader.ReadString(body, "safety_instructions"),
            LotoProcedure = reader.ReadString(body, "loto_procedure"),
            Priority = reader.ReadString(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            Tasks = Rows(reader.ReadArray(body, "tasks"), (row, index) => Task(reader, row, index)),
            Parts = Rows(reader.ReadArray(body, "parts"), (row, index) => Part(reader, row, index)),
        };

    private static Optional<IReadOnlyList<T>?> Rows<T>(Optional<IReadOnlyList<JsonElement>?> sent, Func<JsonElement, int, T> read) =>
        sent.HasValue ? new Optional<IReadOnlyList<T>?>(sent.Value?.Select(read).ToList()) : default;

    private static CmmsPlanTaskInput Task(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
        return new CmmsPlanTaskInput
        {
            Title = reader.ReadString(row, "title", prefix + "title").Value,
            Description = reader.ReadString(row, "description", prefix + "description").Value,
            TaskType = reader.ReadString(row, "task_type", prefix + "task_type").Value,
            Unit = reader.ReadString(row, "unit", prefix + "unit").Value,
            MinValue = reader.ReadDecimal(row, "min_value", prefix + "min_value").Value,
            MaxValue = reader.ReadDecimal(row, "max_value", prefix + "max_value").Value,
            IsRequired = reader.ReadBoolean(row, "is_required", prefix + "is_required").Value,
        };
    }

    private static CmmsPlanPartInput Part(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"parts.{index}.");
        return new CmmsPlanPartInput
        {
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id").Value,
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity").Value,
        };
    }

    private static T SparePart<T>(T command, JsonFieldReader reader, JsonElement body)
        where T : CmmsSparePartFields => command with
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            RecommendedQuantity = reader.ReadDecimal(body, "recommended_quantity"),
            IsCritical = reader.ReadBoolean(body, "is_critical"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            ReorderPoint = reader.ReadDecimal(body, "reorder_point"),
            MinStock = reader.ReadDecimal(body, "min_stock"),
            SafetyStock = reader.ReadDecimal(body, "safety_stock"),
            ReorderQuantity = reader.ReadDecimal(body, "reorder_quantity"),
        };
}
