// <copyright file="QualityControlPlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.ControlPlans;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the control plan bodies.</summary>
public static class QualityControlPlanPayload
{
    /// <summary>Reads a creation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateControlPlanCommand> CreationAsync(JsonElement body, IValidator<CreateControlPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateControlPlanCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ProductCategoryId = reader.ReadGuid(body, "product_category_id"),
            TriggerStage = reader.ReadString(body, "trigger_stage"),
            SamplingMethod = reader.ReadString(body, "sampling_method"),
            SamplingEveryN = reader.ReadInt(body, "sampling_every_n"),
            Aql = reader.ReadDecimal(body, "aql"),
            InspectionLevel = reader.ReadString(body, "inspection_level"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            IsMandatory = reader.ReadBoolean(body, "is_mandatory"),
            Instructions = reader.ReadString(body, "instructions"),
            Parameters = Parameters(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateControlPlanCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateControlPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateControlPlanCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ProductCategoryId = reader.ReadGuid(body, "product_category_id"),
            TriggerStage = reader.ReadString(body, "trigger_stage"),
            SamplingMethod = reader.ReadString(body, "sampling_method"),
            SamplingEveryN = reader.ReadInt(body, "sampling_every_n"),
            Aql = reader.ReadDecimal(body, "aql"),
            InspectionLevel = reader.ReadString(body, "inspection_level"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            IsMandatory = reader.ReadBoolean(body, "is_mandatory"),
            Instructions = reader.ReadString(body, "instructions"),
            Parameters = Parameters(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<ControlPlanParameterLine>?> Parameters(JsonFieldReader reader, JsonElement body)
    {
        var sent = reader.ReadArray(body, "parameters");
        if (sent.Value is not { } entries)
        {
            return default;
        }

        var lines = entries.Select((entry, index) =>
        {
            var key = "parameters." + index.ToString(CultureInfo.InvariantCulture) + ".";
            return new ControlPlanParameterLine
            {
                Name = reader.ReadString(entry, "name", key + "name"),
                CheckType = reader.ReadString(entry, "check_type", key + "check_type"),
                NominalValue = reader.ReadDecimal(entry, "nominal_value", key + "nominal_value"),
                LowerLimit = reader.ReadDecimal(entry, "lower_limit", key + "lower_limit"),
                UpperLimit = reader.ReadDecimal(entry, "upper_limit", key + "upper_limit"),
                Unit = reader.ReadString(entry, "unit", key + "unit"),
                IsCritical = reader.ReadBoolean(entry, "is_critical", key + "is_critical"),
                InstrumentType = reader.ReadString(entry, "instrument_type", key + "instrument_type"),
                Sequence = reader.ReadInt(entry, "sequence", key + "sequence"),
            };
        }).ToList();
        return new Optional<IReadOnlyList<ControlPlanParameterLine>?>(lines);
    }
}
