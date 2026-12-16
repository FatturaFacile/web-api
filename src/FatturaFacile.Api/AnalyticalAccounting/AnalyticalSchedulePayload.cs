// <copyright file="AnalyticalSchedulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.AnalyticalAccounting;

/// <summary>Reads the JSON bodies of the step-down schedules, reporting values of the wrong type with the validation errors.</summary>
public static class AnalyticalSchedulePayload
{
    /// <summary>Reads a new schedule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateScheduleCommand> ScheduleAsync(JsonElement body, IValidator<CreateScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fields = Read(reader, body);
        var command = new CreateScheduleCommand { Name = fields.Name, Description = fields.Description, IsActive = fields.IsActive, Steps = fields.Steps };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateScheduleCommand> ScheduleChangeAsync(Guid id, JsonElement body, IValidator<UpdateScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fields = Read(reader, body);
        var command = new UpdateScheduleCommand { Id = id, Name = fields.Name, Description = fields.Description, IsActive = fields.IsActive, Steps = fields.Steps };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static ScheduleBody Read(JsonFieldReader reader, JsonElement body) =>
        new(
            reader.ReadString(body, "name"),
            reader.ReadString(body, "description"),
            reader.ReadBoolean(body, "is_active"),
            reader.ReadArray(body, "steps").Select((step, index) => ReadStep(reader, step, index)));

    private static ScheduleStepInput ReadStep(JsonFieldReader reader, JsonElement step, int index)
    {
        var key = "steps." + index.ToString(CultureInfo.InvariantCulture);
        return new ScheduleStepInput(
            reader.ReadInt(step, "step_order", key + ".step_order").Value,
            reader.ReadGuid(step, "source_center_id", key + ".source_center_id").Value,
            reader.ReadString(step, "driver_type", key + ".driver_type").Value,
            reader.ReadGuid(step, "allocation_driver_id", key + ".allocation_driver_id").Value,
            reader.ReadBoolean(step, "include_descendants", key + ".include_descendants").Value,
            reader.ReadStructure(step, "fixed_weights_json", key + ".fixed_weights_json").Value,
            reader.ReadStructure(step, "target_filter_json", key + ".target_filter_json").Value);
    }

    private sealed record ScheduleBody(
        Optional<string?> Name,
        Optional<string?> Description,
        Optional<bool?> IsActive,
        Optional<IReadOnlyList<ScheduleStepInput>?> Steps);
}
