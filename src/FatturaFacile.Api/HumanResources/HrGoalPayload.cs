// <copyright file="HrGoalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Goals;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the goals and OKR.</summary>
public static class HrGoalPayload
{
    private static readonly string[] FixedGoalFields = ["goal_cycle_id", "level", "employee_id", "team_id", "key_results"];

    /// <summary>Reads the body of <see cref="CreateGoalCycleCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateGoalCycleCommand> CycleAsync(JsonElement body, IValidator<CreateGoalCycleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateGoalCycleCommand
        {
            Name = reader.ReadString(body, "name"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Status = reader.ReadString(body, "status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateGoalCycleCommand"/>.</summary>
    /// <param name="id">The cycle.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateGoalCycleCommand> CycleChangeAsync(Guid id, JsonElement body, IValidator<UpdateGoalCycleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateGoalCycleCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Status = reader.ReadString(body, "status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateGoalCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateGoalCommand> GoalAsync(JsonElement body, IValidator<CreateGoalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateGoalCommand
        {
            GoalCycleId = reader.ReadGuid(body, "goal_cycle_id"),
            Level = reader.ReadString(body, "level"),
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            TeamId = reader.ReadGuid(body, "team_id"),
            ParentGoalId = reader.ReadGuid(body, "parent_goal_id"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Weight = reader.ReadDecimal(body, "weight"),
            DueOn = reader.ReadDateOnly(body, "due_on"),
            Status = reader.ReadString(body, "status"),
            KeyResults = reader.ReadArray(body, "key_results").Value?.Select((item, index) => KeyResultInput(reader, item, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateGoalCommand"/>.</summary>
    /// <param name="id">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateGoalCommand> GoalChangeAsync(Guid id, JsonElement body, IValidator<UpdateGoalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateGoalCommand
        {
            Id = id,
            ParentGoalId = reader.ReadGuid(body, "parent_goal_id"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Weight = reader.ReadDecimal(body, "weight"),
            DueOn = reader.ReadDateOnly(body, "due_on"),
            Status = reader.ReadString(body, "status"),
            Prohibited = [.. FixedGoalFields.Where(field => body.ValueKind == JsonValueKind.Object && body.TryGetProperty(field, out var value) && value.ValueKind != JsonValueKind.Null)],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddGoalKeyResultCommand"/>.</summary>
    /// <param name="goalId">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddGoalKeyResultCommand> KeyResultAsync(Guid goalId, JsonElement body, IValidator<AddGoalKeyResultCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddGoalKeyResultCommand
        {
            GoalId = goalId,
            Metric = reader.ReadString(body, "metric"),
            Unit = reader.ReadString(body, "unit"),
            StartValue = reader.ReadDecimal(body, "start_value"),
            TargetValue = reader.ReadDecimal(body, "target_value"),
            CurrentValue = reader.ReadDecimal(body, "current_value"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateGoalKeyResultCommand"/>.</summary>
    /// <param name="id">The key result.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateGoalKeyResultCommand> KeyResultChangeAsync(Guid id, JsonElement body, IValidator<UpdateGoalKeyResultCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateGoalKeyResultCommand
        {
            Id = id,
            Metric = reader.ReadString(body, "metric"),
            Unit = reader.ReadString(body, "unit"),
            StartValue = reader.ReadDecimal(body, "start_value"),
            TargetValue = reader.ReadDecimal(body, "target_value"),
            CurrentValue = reader.ReadDecimal(body, "current_value"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CheckInGoalCommand"/>.</summary>
    /// <param name="goalId">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CheckInGoalCommand> CheckInAsync(Guid goalId, JsonElement body, IValidator<CheckInGoalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CheckInGoalCommand
        {
            GoalId = goalId,
            KeyResultId = reader.ReadGuid(body, "key_result_id"),
            Value = reader.ReadDecimal(body, "value"),
            Progress = reader.ReadDecimal(body, "progress"),
            Comment = reader.ReadString(body, "comment"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static GoalKeyResultInput KeyResultInput(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"key_results.{index}.");
        return new GoalKeyResultInput
        {
            Metric = reader.ReadString(item, "metric", path + "metric"),
            Unit = reader.ReadString(item, "unit", path + "unit"),
            StartValue = reader.ReadDecimal(item, "start_value", path + "start_value"),
            TargetValue = reader.ReadDecimal(item, "target_value", path + "target_value"),
            CurrentValue = reader.ReadDecimal(item, "current_value", path + "current_value"),
        };
    }
}
