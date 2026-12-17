// <copyright file="QmcPlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Plans;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the inspection plan requests.</summary>
public static class QmcPlanPayload
{
    /// <summary>Reads the body of a new plan; the code is upper-cased.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateInspectionPlanCommand> CreationAsync(JsonElement body, IValidator<CreateInspectionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInspectionPlanCommand
        {
            Code = reader.ReadString(body, "code").Value?.Trim().ToUpperInvariant(),
            Name = reader.ReadString(body, "name"),
            Scope = reader.ReadString(body, "scope"),
            ItemId = reader.ReadGuid(body, "item_id"),
            ItemCategory = reader.ReadString(body, "item_category"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            ProductionOrderReference = reader.ReadString(body, "production_order_reference"),
            Standards = reader.ReadBooleanMap(body, "standards"),
            SamplingMethod = reader.ReadString(body, "sampling_method"),
            AqlLevel = reader.ReadString(body, "aql_level"),
            SampleSize = reader.ReadInt(body, "sample_size"),
            Description = reader.ReadString(body, "description"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Items = Items(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateInspectionPlanCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateInspectionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateInspectionPlanCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Scope = reader.ReadString(body, "scope"),
            ItemId = reader.ReadGuid(body, "item_id"),
            ItemCategory = reader.ReadString(body, "item_category"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            ProductionOrderReference = reader.ReadString(body, "production_order_reference"),
            Standards = reader.ReadBooleanMap(body, "standards"),
            SamplingMethod = reader.ReadString(body, "sampling_method"),
            AqlLevel = reader.ReadString(body, "aql_level"),
            SampleSize = reader.ReadInt(body, "sample_size"),
            Description = reader.ReadString(body, "description"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Items = Items(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new revision.</summary>
    /// <param name="id">The active revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReviseInspectionPlanCommand> RevisionAsync(Guid id, JsonElement body, IValidator<ReviseInspectionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReviseInspectionPlanCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Scope = reader.ReadString(body, "scope"),
            ItemId = reader.ReadGuid(body, "item_id"),
            ItemCategory = reader.ReadString(body, "item_category"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            ProductionOrderReference = reader.ReadString(body, "production_order_reference"),
            Standards = reader.ReadBooleanMap(body, "standards"),
            SamplingMethod = reader.ReadString(body, "sampling_method"),
            AqlLevel = reader.ReadString(body, "aql_level"),
            SampleSize = reader.ReadInt(body, "sample_size"),
            Description = reader.ReadString(body, "description"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Items = Items(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<InspectionPlanItemInput>?> Items(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "items");
        return array.HasValue
            ? new Optional<IReadOnlyList<InspectionPlanItemInput>?>(array.Value?.Select((row, index) => Item(reader, row, index)).ToList())
            : default;
    }

    private static InspectionPlanItemInput Item(JsonFieldReader reader, JsonElement row, int index)
    {
        if (row.ValueKind != JsonValueKind.Object)
        {
            return new InspectionPlanItemInput();
        }

        string Key(string name) => "items." + index.ToString(CultureInfo.InvariantCulture) + "." + name;
        return new InspectionPlanItemInput
        {
            CharacteristicCode = reader.ReadString(row, "characteristic_code", Key("characteristic_code")).Value,
            Name = reader.ReadString(row, "name", Key("name")).Value,
            InspectionType = reader.ReadString(row, "inspection_type", Key("inspection_type")).Value,
            Unit = reader.ReadString(row, "unit", Key("unit")).Value,
            Nominal = reader.ReadDecimal(row, "nominal", Key("nominal")).Value,
            Lsl = reader.ReadDecimal(row, "lsl", Key("lsl")).Value,
            Usl = reader.ReadDecimal(row, "usl", Key("usl")).Value,
            WarningMarginPct = reader.ReadDecimal(row, "warning_margin_pct", Key("warning_margin_pct")).Value,
            Severity = reader.ReadString(row, "severity", Key("severity")).Value,
            InstrumentType = reader.ReadString(row, "instrument_type", Key("instrument_type")).Value,
            IsMandatory = reader.ReadBoolean(row, "is_mandatory", Key("is_mandatory")).Value,
            SortOrder = reader.ReadInt(row, "sort_order", Key("sort_order")).Value,
            MaxDefects = reader.ReadInt(row, "max_defects", Key("max_defects")).Value,
            Notes = reader.ReadString(row, "notes", Key("notes")).Value,
        };
    }
}
