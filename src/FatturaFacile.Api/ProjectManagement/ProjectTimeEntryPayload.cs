// <copyright file="ProjectTimeEntryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the bodies of single entries, timers and rate cards.</summary>
public static class ProjectTimeEntryPayload
{
    /// <summary>Reads a new entry.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LogTimeCommand> LogAsync(Guid projectId, JsonElement body, IValidator<LogTimeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LogTimeCommand
        {
            ProjectId = projectId,
            UserId = reader.ReadGuid(body, "user_id"),
            Fields = Fields(reader, body),
            Submit = reader.ReadBoolean(body, "submit"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateTimeEntryCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateTimeEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTimeEntryCommand { Id = id, Fields = Fields(reader, body) };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectTimeEntryCommand> RejectAsync(Guid id, JsonElement? body, IValidator<RejectTimeEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectTimeEntryCommand
        {
            Id = id,
            Reason = body is { } sent ? reader.ReadString(sent, "reason") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a timer start.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartTimerCommand> StartAsync(JsonElement body, IValidator<StartTimerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartTimerCommand
        {
            ProjectId = reader.ReadGuid(body, "project_id"),
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
            TicketId = reader.ReadGuid(body, "ticket_id"),
            ActivityTypeCode = reader.ReadString(body, "activity_type_code"),
            IsBillable = reader.ReadBoolean(body, "is_billable"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a timer stop.</summary>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StopTimerCommand> StopAsync(JsonElement? body, IValidator<StopTimerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StopTimerCommand { Description = body is { } sent ? reader.ReadString(sent, "description") : default };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rate card.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRateCardCommand> RateCardAsync(JsonElement body, IValidator<CreateRateCardCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRateCardCommand
        {
            ProjectId = reader.ReadGuid(body, "project_id"),
            UserId = reader.ReadGuid(body, "user_id"),
            Role = reader.ReadString(body, "role"),
            CostRate = reader.ReadDecimal(body, "cost_rate"),
            BillRate = reader.ReadDecimal(body, "bill_rate"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static TimeEntryFields Fields(JsonFieldReader reader, JsonElement body) => new()
    {
        WorkDate = reader.ReadDateOnly(body, "work_date"),
        HoursWorked = reader.ReadDecimal(body, "hours_worked"),
        OvertimeHours = reader.ReadDecimal(body, "overtime_hours"),
        TaskId = reader.ReadGuid(body, "task_id"),
        Role = reader.ReadString(body, "role"),
        IsBillable = reader.ReadBoolean(body, "is_billable"),
        CustomCostRate = reader.ReadDecimal(body, "custom_cost_rate"),
        CustomChargeRate = reader.ReadDecimal(body, "custom_charge_rate"),
        WorkSummary = reader.ReadString(body, "work_summary"),
    };
}
